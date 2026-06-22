using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.Common;
using Kafeeli.Core.ServiceContracts.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private const string InvalidCredentialsMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";

    private readonly IAuthRegisterService _authRegisterService;
    private readonly IAuthLoginService _authLoginService;
    private readonly IAuthRefreshTokenService _authRefreshTokenService;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IPasswordResetService _passwordResetService;

    // AuthController depends on focused services so each auth use case stays simple and explicit.
    public AuthController(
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

    /// <summary>
    /// Registers a new Sponsor or Guardian account.
    /// </summary>
    /// <param name="request">Unified registration details.</param>
    /// <returns>The created account result without authentication tokens.</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(Result<RegisterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<RegisterResponse>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // One endpoint is used because Sponsor and Guardian share the same registration fields.
        // AccountType tells the service which business profile should be created after Identity creates the login user.
        var result = await _authRegisterService.RegisterAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Logs in a user with email and password.
    /// </summary>
    /// <param name="request">Login details.</param>
    /// <returns>The authentication tokens for the user.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(Result<AuthResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<AuthResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<AuthResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authLoginService.LoginAsync(request);

        if (!result.Success)
        {
            if (result.Message == InvalidCredentialsMessage)
            {
                return Unauthorized(result);
            }

            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Refreshes an access token using a refresh token.
    /// </summary>
    /// <param name="request">Refresh token details.</param>
    /// <returns>A new authentication token result.</returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(Result<RefreshTokenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<RefreshTokenResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _authRefreshTokenService.RefreshTokenAsync(request);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Sends an email confirmation link when applicable.
    /// </summary>
    /// <param name="request">Email confirmation request details.</param>
    /// <returns>The email confirmation result.</returns>
    [HttpPost("send-email-confirmation")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SendEmailConfirmation([FromBody] SendEmailConfirmationRequest request)
    {
        // send-email-confirmation is used for resend when a registered user needs a new verification link.
        var result = await _emailVerificationService.SendEmailConfirmationAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Verifies a user's email confirmation request.
    /// </summary>
    /// <param name="request">Email verification details.</param>
    /// <returns>The email verification result.</returns>
    [HttpPost("verify-email")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        // verify-email confirms the Identity request and updates EmailConfirmed in AspNetUsers.
        var result = await _emailVerificationService.VerifyEmailAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Sends a password reset link when the email belongs to an account.
    /// </summary>
    /// <param name="request">Forgot password request details.</param>
    /// <returns>A generic password reset request result.</returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await _passwordResetService.ForgotPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Resets a user's password using a reset request.
    /// </summary>
    /// <param name="request">Reset password details.</param>
    /// <returns>The password reset result.</returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<bool>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _passwordResetService.ResetPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
