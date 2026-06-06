using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Kafeeli.Infrastructure.Auth;

public class PasswordResetService : IPasswordResetService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public PasswordResetService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result<string>.Failure("Email is required.");
        }

        var email = request.Email.Trim().ToLower();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<string>.Failure("User not found.");
        }

        if (!user.IsActive)
        {
            return Result<string>.Failure("Your account is disabled.");
        }

        // Identity owns password reset tokens. This does not require the old
        // PasswordResetToken table because Identity validates tokens from its token provider.
        // GeneratePasswordResetTokenAsync creates a secure reset token for this user.
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);

        // Development/testing only: return the token so Swagger can complete the reset flow.
        // Later this token will be sent by email as a reset link/code instead.
        return Result<string>.SuccessResult(token, "Password reset token generated.");
    }

    public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result<bool>.Failure("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Result<bool>.Failure("Token is required.");
        }

        if (string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return Result<bool>.Failure("NewPassword is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ConfirmPassword))
        {
            return Result<bool>.Failure("ConfirmPassword is required.");
        }

        if (request.NewPassword != request.ConfirmPassword)
        {
            return Result<bool>.Failure("NewPassword and ConfirmPassword do not match.");
        }

        var email = request.Email.Trim().ToLower();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<bool>.Failure("User not found.");
        }

        if (!user.IsActive)
        {
            return Result<bool>.Failure("Your account is disabled.");
        }

        // ResetPasswordAsync validates the Identity token and changes PasswordHash when valid.
        var resetResult = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

        if (!resetResult.Succeeded)
        {
            var errors = resetResult.Errors
                .Select(error => error.Description)
                .Distinct()
                .ToList();

            return Result<bool>.Failure(errors, "Password reset failed.");
        }

        return Result<bool>.SuccessResult(true, "Password reset successfully.");
    }
}
