using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Kafeeli.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Kafeeli.Infrastructure.Auth;

public class AuthLoginService : IAuthLoginService
{
    private const int AccessTokenExpirationMinutes = 60;

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthLoginService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        // UserManager finds Identity users, and SignInManager checks passwords using
        // Identity's password hashing instead of the legacy custom password hash.
        var errors = ValidateLoginRequest(request);

        if (errors.Count > 0)
        {
            return Result<AuthResponse>.Failure(errors, "Login failed.");
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        if (user is null)
        {
            return Result<AuthResponse>.Failure("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return Result<AuthResponse>.Failure("User account is inactive.");
        }

        if (!user.EmailConfirmed)
        {
            // Login is blocked until Identity's EmailConfirmed flag is true.
            // The flag is set by ConfirmEmailAsync after the user provides a valid token.
            return Result<AuthResponse>.Failure("Please confirm your email before login.");
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: false);

        if (!passwordResult.Succeeded)
        {
            return Result<AuthResponse>.Failure("Invalid email or password.");
        }

        // Identity roles replace the custom role table for Identity-created users.
        var roles = await _userManager.GetRolesAsync(user);
        var now = DateTime.UtcNow;
        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        var refreshTokenExpiresAt = GetRefreshTokenExpiresAt(request.RememberMe, now);

        // RefreshToken remains custom because JWT refresh-token rotation is app-specific.
        // The token value is still stored hashed.
        // RememberMe does not make the access token longer. It only makes the refresh token last longer.
        _context.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now, refreshTokenExpiresAt));
        await _context.SaveChangesAsync();

        var authResponse = await CreateAuthResponseAsync(user, roles, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Login successful.");
    }

    private static List<string> ValidateLoginRequest(LoginRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        return errors;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private DateTime GetRefreshTokenExpiresAt(bool rememberMe, DateTime now)
    {
        var expirationDays = rememberMe
            ? _jwtOptions.RememberMeRefreshTokenExpirationDays
            : _jwtOptions.RefreshTokenExpirationDays;

        return now.AddDays(expirationDays);
    }

    private RefreshToken CreateRefreshToken(
        Guid userId,
        string refreshToken,
        DateTime now,
        DateTime expiresAt)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = _passwordHasher.HashPassword(refreshToken),
            ExpiresAt = expiresAt,
            CreatedAt = now
        };
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        ApplicationUser user,
        IEnumerable<string> roles,
        string refreshToken,
        DateTime now)
    {
        var roleList = roles.ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(user, roleList);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = now.AddMinutes(AccessTokenExpirationMinutes),
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roleList
        };
    }
}
