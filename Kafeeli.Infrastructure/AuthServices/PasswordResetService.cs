using System.Net;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Core.ServiceContracts.Email;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kafeeli.Infrastructure.Auth;

public class PasswordResetService : IPasswordResetService
{
    private const string ForgotPasswordGenericMessage = "إذا كان البريد الإلكتروني مسجلًا، سيتم إرسال تعليمات إعادة تعيين كلمة المرور إليه.";
    private const string ForgotPasswordFailureMessage = "تعذر إرسال تعليمات إعادة تعيين كلمة المرور. يرجى المحاولة لاحقًا.";
    private const string InvalidResetTokenMessage = "رابط إعادة تعيين كلمة المرور غير صالح أو منتهي الصلاحية.";
    private const string EmailTextColor = "#1f2937";
    private const string EmailPrimaryColor = "#0f766e";
    private const string EmailPrimaryTextColor = "#ffffff";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSenderService _emailSenderService;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<PasswordResetService> _logger;

    public PasswordResetService(
        UserManager<ApplicationUser> userManager,
        IEmailSenderService emailSenderService,
        IOptions<EmailOptions> emailOptions,
        ILogger<PasswordResetService> logger)
    {
        _userManager = userManager;
        _emailSenderService = emailSenderService;
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<bool>.SuccessResult(true, ForgotPasswordGenericMessage);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebUtility.UrlEncode(token);

        try
        {
            var frontendBaseUrl = GetFrontendBaseUrl();
            var resetLink = $"{frontendBaseUrl}/reset-password?userId={user.Id}&token={encodedToken}";
            var htmlBody = BuildPasswordResetBody(resetLink);

            await _emailSenderService.SendEmailAsync(
                email,
                "إعادة تعيين كلمة المرور في منصة كفيلي",
                htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Password reset email could not be sent to {Email}.",
                email);

            return Result<bool>.Failure(ForgotPasswordFailureMessage);
        }

        return Result<bool>.SuccessResult(true, ForgotPasswordGenericMessage);
    }

    public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive)
        {
            return InvalidResetTokenResult();
        }

        var decodedToken = WebUtility.UrlDecode(request.Token);
        var resetResult = await _userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

        if (!resetResult.Succeeded)
        {
            if (resetResult.Errors.Any(error => error.Code == "InvalidToken"))
            {
                return InvalidResetTokenResult();
            }

            var errors = resetResult.Errors
                .Select(MapIdentityError)
                .Distinct()
                .ToList();

            return Result<bool>.Failure(errors, "فشل إعادة تعيين كلمة المرور.");
        }

        return Result<bool>.SuccessResult(true, "تم إعادة تعيين كلمة المرور بنجاح.");
    }

    private string GetFrontendBaseUrl()
    {
        if (string.IsNullOrWhiteSpace(_emailOptions.FrontendBaseUrl))
        {
            throw new InvalidOperationException("Email FrontendBaseUrl is not configured.");
        }

        return _emailOptions.FrontendBaseUrl.TrimEnd('/');
    }

    private static Result<bool> InvalidResetTokenResult()
    {
        return new Result<bool>
        {
            Success = false,
            Message = InvalidResetTokenMessage,
            Data = false,
            Errors = new List<string>()
        };
    }

    private static string BuildPasswordResetBody(string resetLink)
    {
        var resetPasswordUrl = WebUtility.HtmlEncode(resetLink);

        return $"""
            <div dir="rtl" style="font-family: Arial, sans-serif; line-height: 1.6; color: {EmailTextColor}; text-align: right;">
                <p>السلام عليكم،</p>
                <p>تلقينا طلبًا لإعادة تعيين كلمة المرور لحسابك في منصة كفيلي.</p>
                <p>يمكنك إعادة تعيين كلمة المرور من خلال الضغط على الرابط التالي:</p>
                <p>
                    <a href="{resetPasswordUrl}" style="display: inline-block; padding: 10px 16px; background-color: {EmailPrimaryColor}; color: {EmailPrimaryTextColor}; text-decoration: none; border-radius: 4px;">
                        إعادة تعيين كلمة المرور
                    </a>
                </p>
                <p>إذا لم يعمل الزر، يمكنك فتح الرابط من هنا:</p>
                <p><a href="{resetPasswordUrl}">فتح رابط إعادة التعيين</a></p>
                <p>إذا لم تطلب إعادة تعيين كلمة المرور، يمكنك تجاهل هذه الرسالة.</p>
            </div>
            """;
    }

    private static string MapIdentityError(IdentityError error)
    {
        return error.Code switch
        {
            "PasswordTooShort" => "كلمة المرور قصيرة جدًا.",
            "PasswordRequiresNonAlphanumeric" => "كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل.",
            "PasswordRequiresDigit" => "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.",
            "PasswordRequiresLower" => "كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل.",
            "PasswordRequiresUpper" => "كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل.",
            "InvalidEmail" => "صيغة البريد الإلكتروني غير صحيحة.",
            _ => "فشل إعادة تعيين كلمة المرور."
        };
    }
}
