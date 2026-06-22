using System.Data;
using System.Net;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Core.ServiceContracts.Email;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Kafeeli.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kafeeli.Infrastructure.Auth;

public class EmailVerificationService : IEmailVerificationService
{
    private const int ResendCooldownSeconds = 60;
    private const int MaxResendRequestsPerHour = 5;
    private const string SendConfirmationMessage = "تم إرسال رابط تأكيد البريد الإلكتروني.";
    private const string AlreadyConfirmedMessage = "البريد الإلكتروني مؤكد مسبقًا.";
    private const string CooldownMessage = "يرجى الانتظار 60 ثانية قبل طلب رابط تأكيد جديد.";
    private const string HourlyLimitMessage = "تم تجاوز الحد المسموح لإرسال روابط التأكيد. يرجى المحاولة لاحقًا.";
    private const string InvalidVerificationMessage = "رابط تأكيد البريد الإلكتروني غير صالح أو منتهي الصلاحية.";
    private const string EmailTextColor = "#1f2937";
    private const string EmailPrimaryColor = "#0f766e";
    private const string EmailPrimaryTextColor = "#ffffff";

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSenderService _emailSenderService;
    private readonly EmailOptions _emailOptions;
    private readonly ILogger<EmailVerificationService> _logger;

    public EmailVerificationService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailSenderService emailSenderService,
        IOptions<EmailOptions> emailOptions,
        ILogger<EmailVerificationService> logger)
    {
        _context = context;
        _userManager = userManager;
        _emailSenderService = emailSenderService;
        _emailOptions = emailOptions.Value;
        _logger = logger;
    }

    public async Task<Result<bool>> SendEmailConfirmationAsync(SendEmailConfirmationRequest request)
    {
        return await SendEmailConfirmationAsync(request, applyResendRateLimit: true);
    }

    public async Task<Result<bool>> SendInitialEmailConfirmationAsync(SendEmailConfirmationRequest request)
    {
        return await SendEmailConfirmationAsync(request, applyResendRateLimit: false);
    }

    public async Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request)
    {
        if (!Guid.TryParse(request.UserId, out var userId))
        {
            return InvalidVerificationResult();
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return InvalidVerificationResult();
        }

        if (user.EmailConfirmed)
        {
            return Result<bool>.SuccessResult(true, "تم تأكيد بريدك الإلكتروني بنجاح.");
        }

        var decodedToken = WebUtility.UrlDecode(request.Token);
        var confirmResult = await _userManager.ConfirmEmailAsync(user, decodedToken);

        if (!confirmResult.Succeeded)
        {
            return InvalidVerificationResult();
        }

        return Result<bool>.SuccessResult(true, "تم تأكيد بريدك الإلكتروني بنجاح.");
    }

    private async Task<Result<bool>> SendEmailConfirmationAsync(
        SendEmailConfirmationRequest request,
        bool applyResendRateLimit)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<bool>.SuccessResult(true, SendConfirmationMessage);
        }

        if (user.EmailConfirmed)
        {
            return Result<bool>.SuccessResult(true, AlreadyConfirmedMessage);
        }

        if (applyResendRateLimit)
        {
            var rateLimitResult = await RecordResendRequestAsync(email, user.Id);

            if (!rateLimitResult.Success)
            {
                return rateLimitResult;
            }
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebUtility.UrlEncode(token);
        var subject = "تأكيد حسابك في منصة كفيلي";

        try
        {
            var frontendBaseUrl = GetFrontendBaseUrl();
            var verificationLink = $"{frontendBaseUrl}/verify-email?userId={user.Id}&token={encodedToken}";
            var htmlBody = BuildEmailConfirmationBody(verificationLink);

            await _emailSenderService.SendEmailAsync(email, subject, htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Email verification message could not be sent to {Email}.",
                email);

            return Result<bool>.Failure("تعذر إرسال رابط تأكيد البريد الإلكتروني.");
        }

        return Result<bool>.SuccessResult(true, SendConfirmationMessage);
    }

    private async Task<Result<bool>> RecordResendRequestAsync(string email, Guid userId)
    {
        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            var now = DateTime.UtcNow;
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var result = await CheckResendRateLimitAsync(email, now);

                if (!result.Success)
                {
                    await transaction.RollbackAsync();
                    return result;
                }

                _context.EmailConfirmationResendRequests.Add(new EmailConfirmationResendRequest
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Email = email,
                    CreatedAt = now
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();
                throw;
            }
        });
    }

    private async Task<Result<bool>> CheckResendRateLimitAsync(string email, DateTime now)
    {
        var cooldownThreshold = now.AddSeconds(-ResendCooldownSeconds);
        var latestRequestAt = await _context.EmailConfirmationResendRequests
            .Where(request => request.Email == email)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => (DateTime?)request.CreatedAt)
            .FirstOrDefaultAsync();

        if (latestRequestAt.HasValue && latestRequestAt.Value > cooldownThreshold)
        {
            return Result<bool>.Failure(CooldownMessage);
        }

        var oneHourThreshold = now.AddHours(-1);
        var requestsInLastHour = await _context.EmailConfirmationResendRequests
            .CountAsync(request => request.Email == email && request.CreatedAt >= oneHourThreshold);

        if (requestsInLastHour >= MaxResendRequestsPerHour)
        {
            return Result<bool>.Failure(HourlyLimitMessage);
        }

        return Result<bool>.SuccessResult(true, SendConfirmationMessage);
    }

    private string GetFrontendBaseUrl()
    {
        if (string.IsNullOrWhiteSpace(_emailOptions.FrontendBaseUrl))
        {
            throw new InvalidOperationException("Email FrontendBaseUrl is not configured.");
        }

        return _emailOptions.FrontendBaseUrl.TrimEnd('/');
    }

    private static Result<bool> InvalidVerificationResult()
    {
        return new Result<bool>
        {
            Success = false,
            Message = InvalidVerificationMessage,
            Data = false,
            Errors = new List<string>()
        };
    }

    private static string BuildEmailConfirmationBody(string verificationLink)
    {
        var confirmationUrl = WebUtility.HtmlEncode(verificationLink);

        return $"""
            <div dir="rtl" style="font-family: Arial, sans-serif; line-height: 1.6; color: {EmailTextColor}; text-align: right;">
                <p>السلام عليكم،</p>
                <p>شكرًا للتسجيل في منصة كفيلي.</p>
                <p>يرجى تأكيد بريدك الإلكتروني من خلال الضغط على الرابط التالي:</p>
                <p>
                    <a href="{confirmationUrl}" style="display: inline-block; padding: 10px 16px; background-color: {EmailPrimaryColor}; color: {EmailPrimaryTextColor}; text-decoration: none; border-radius: 4px;">
                        تأكيد البريد الإلكتروني
                    </a>
                </p>
                <p>إذا لم يعمل الزر، يمكنك فتح الرابط من هنا:</p>
                <p><a href="{confirmationUrl}">فتح رابط التفعيل</a></p>
                <p>إذا لم تقم بإنشاء حساب في كفيلي، يمكنك تجاهل هذه الرسالة.</p>
            </div>
            """;
    }
}
