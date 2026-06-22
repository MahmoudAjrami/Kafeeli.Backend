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
    private const string InvalidCredentialsMessage = "البريد الإلكتروني أو كلمة المرور غير صحيحة.";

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
        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        if (user is null)
        {
            return Result<AuthResponse>.Failure(InvalidCredentialsMessage);
        }

        if (!user.IsActive)
        {
            return Result<AuthResponse>.Failure(InvalidCredentialsMessage);
        }

        if (!user.EmailConfirmed)
        {
            return Result<AuthResponse>.Failure("يرجى تأكيد بريدك الإلكتروني قبل تسجيل الدخول.");
        }

        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: false);

        if (!passwordResult.Succeeded)
        {
            return Result<AuthResponse>.Failure(InvalidCredentialsMessage);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var now = DateTime.UtcNow;
        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        var refreshTokenExpiresAt = GetRefreshTokenExpiresAt(request.RememberMe, now);

        _context.RefreshTokens.Add(CreateRefreshToken(user.Id, refreshToken, now, refreshTokenExpiresAt));
        await _context.SaveChangesAsync();

        var authResponse = CreateAuthResponse(user, roles, refreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "تم تسجيل الدخول بنجاح.");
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

    private AuthResponse CreateAuthResponse(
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
