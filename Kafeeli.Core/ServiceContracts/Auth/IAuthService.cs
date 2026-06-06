using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

// This interface groups all authentication use cases in one junior-friendly service contract,
// while still keeping controllers separated from business logic.
public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(SponsorRegisterRequest request);

    Task<Result<AuthResponse>> RegisterGuardianAsync(GuardianRegisterRequest request);

    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);

    Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);

    Task<Result<string>> SendEmailConfirmationAsync(SendEmailConfirmationRequest request);

    Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request);

    Task<Result<string>> ForgotPasswordAsync(ForgotPasswordRequest request);

    Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request);
}
