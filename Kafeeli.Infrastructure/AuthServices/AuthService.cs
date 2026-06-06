using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;

namespace Kafeeli.Infrastructure.Auth;

// AuthService is a junior-friendly facade: it groups auth operations in one place
// while keeping the existing focused services and working logic unchanged.
public class AuthService : IAuthService
{
    private readonly IAuthRegisterService _authRegisterService;
    private readonly IAuthLoginService _authLoginService;
    private readonly IAuthRefreshTokenService _authRefreshTokenService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IPasswordResetService _passwordResetService;

    public AuthService(
        IAuthRegisterService authRegisterService,
        IAuthLoginService authLoginService,
        IAuthRefreshTokenService authRefreshTokenService,
        IEmailVerificationService emailVerificationService,
        IPasswordResetService passwordResetService)
    {
        _authRegisterService = authRegisterService;
        _authLoginService = authLoginService;
        _authRefreshTokenService = authRefreshTokenService;
        _emailVerificationService = emailVerificationService;
        _passwordResetService = passwordResetService;
    }

    public Task<Result<AuthResponse>> RegisterAsync(SponsorRegisterRequest request)
    {
        return _authRegisterService.RegisterSponsorAsync(request);
    }

    public Task<Result<AuthResponse>> RegisterGuardianAsync(GuardianRegisterRequest request)
    {
        return _authRegisterService.RegisterGuardianAsync(request);
    }

    public Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        return _authLoginService.LoginAsync(request);
    }

    public Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        return _authRefreshTokenService.RefreshTokenAsync(request);
    }

    public Task<Result<string>> SendEmailConfirmationAsync(SendEmailConfirmationRequest request)
    {
        return _emailVerificationService.SendEmailConfirmationAsync(request);
    }

    public Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request)
    {
        return _emailVerificationService.VerifyEmailAsync(request);
    }

    public Task<Result<string>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        return _passwordResetService.ForgotPasswordAsync(request);
    }

    public Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        return _passwordResetService.ResetPasswordAsync(request);
    }
}
