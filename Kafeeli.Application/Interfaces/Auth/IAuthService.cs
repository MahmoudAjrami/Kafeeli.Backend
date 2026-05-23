using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Auth;

namespace Kafeeli.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);

    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);

    Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);

    Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request);

    Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequest request);

    Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request);
}
