using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // AuthController depends on one auth contract so the controller stays simple
    // and junior-friendly while business logic remains inside services.
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register-Sponsor")]
    // IActionResult lets this endpoint return different HTTP responses, such as 200 OK
    // for success or 400 Bad Request when validation or registration fails.
    public async Task<IActionResult> RegisterSponsor([FromBody] SponsorRegisterRequest request)
    {
        // Register creates the user account, assigns a role, and returns JWT tokens.
        var result = await _authService.RegisterAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("register-guardian")]
    // Guardian registration has a separate endpoint because guardians must provide profile
    // details such as NationalId, Address, and City during registration.
    public async Task<IActionResult> RegisterGuardian([FromBody] GuardianRegisterRequest request)
    {
        var result = await _authService.RegisterGuardianAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("login")]
    // Login checks the user's credentials and returns access and refresh tokens when valid.
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("refresh-token")]
    // Refresh token creates a new access token without asking the user to enter the password again.
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _authService.RefreshTokenAsync(request);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    [HttpPost("send-email-confirmation")]
    // Development endpoint for generating an Identity email confirmation token.
    // In a later phase, the token will be sent by email instead of returned in the API response.
    public async Task<IActionResult> SendEmailConfirmation([FromBody] SendEmailConfirmationRequest request)
    {
        var result = await _authService.SendEmailConfirmationAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("verify-email")]
    // Verifies the Identity email confirmation token and marks the user email as confirmed.
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        var result = await _authService.VerifyEmailAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("forgot-password")]
    // Requests an Identity password reset token. Development only: the token is returned
    // in the response for Swagger testing; later it should be sent by email.
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var result = await _authService.ForgotPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("reset-password")]
    // Completes the Identity password reset flow by validating the token and changing the password.
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _authService.ResetPasswordAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
