using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Kafeeli.Infrastructure.Auth;

public class EmailVerificationService : IEmailVerificationService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public EmailVerificationService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<string>> SendEmailConfirmationAsync(SendEmailConfirmationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result<string>.Failure("Email is required.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Result<string>.Failure("User not found.");
        }

        if (user.EmailConfirmed)
        {
            return Result<string>.SuccessResult("Email is already confirmed.");
        }

        // Identity creates a secure email confirmation token for this specific user.
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        // Development only: return the token for Swagger testing.
        // Later this token should be sent by email as a link or code instead.
        return Result<string>.SuccessResult(token, "Email confirmation token generated.");
    }

    public async Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request)
    {
        if (request.UserId == Guid.Empty)
        {
            return Result<bool>.Failure("UserId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Token))
        {
            return Result<bool>.Failure("Token is required.");
        }

        var user = await _userManager.FindByIdAsync(request.UserId.ToString());

        if (user is null)
        {
            return Result<bool>.Failure("User not found.");
        }

        if (user.EmailConfirmed)
        {
            return Result<bool>.SuccessResult(true, "Email is already confirmed.");
        }

        // Identity owns EmailConfirmed. ConfirmEmailAsync validates the token and,
        // when valid, sets EmailConfirmed = true on the user.
        var confirmResult = await _userManager.ConfirmEmailAsync(user, request.Token);

        if (!confirmResult.Succeeded)
        {
            var errors = confirmResult.Errors
                .Select(error => error.Description)
                .Distinct()
                .ToList();

            return Result<bool>.Failure(errors, "Email confirmation failed.");
        }

        return Result<bool>.SuccessResult(true, "Email confirmed successfully.");
    }
}
