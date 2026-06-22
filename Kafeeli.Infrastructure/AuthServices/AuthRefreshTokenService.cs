using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Auth;

public class AuthRefreshTokenService : IAuthRefreshTokenService
{
    private const int AccessTokenExpirationMinutes = 60;
    private const int RefreshTokenExpirationDays = 7;
    private const string InvalidRefreshTokenMessage = "رمز التحديث غير صالح أو منتهي الصلاحية.";

    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthRefreshTokenService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _userManager = userManager;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var now = DateTime.UtcNow;

        var refreshTokens = await _context.RefreshTokens
            .Include(refreshToken => refreshToken.User)
            .Where(refreshToken =>
                refreshToken.RevokedAt == null &&
                refreshToken.ExpiresAt > now)
            .ToListAsync();

        var matchedRefreshToken = refreshTokens
            .FirstOrDefault(refreshToken =>
                _passwordHasher.VerifyPassword(request.RefreshToken, refreshToken.TokenHash));

        if (matchedRefreshToken is null)
        {
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshTokenMessage);
        }

        var user = matchedRefreshToken.User;
        if (user is null || !user.IsActive)
        {
            return Result<RefreshTokenResponse>.Failure(InvalidRefreshTokenMessage);
        }

        var roles = await _userManager.GetRolesAsync(user);

        matchedRefreshToken.RevokedAt = now;
        matchedRefreshToken.UpdatedAt = now;

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(CreateRefreshToken(matchedRefreshToken.UserId, newRefreshToken, now));
        await _context.SaveChangesAsync();

        var response = CreateRefreshTokenResponse(user, roles, newRefreshToken, now);

        return Result<RefreshTokenResponse>.SuccessResult(response, "تم تحديث رمز الوصول بنجاح.");
    }

    private RefreshToken CreateRefreshToken(Guid userId, string refreshToken, DateTime now)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = _passwordHasher.HashPassword(refreshToken),
            ExpiresAt = now.AddDays(RefreshTokenExpirationDays),
            CreatedAt = now
        };
    }

    private RefreshTokenResponse CreateRefreshTokenResponse(
        ApplicationUser user,
        IEnumerable<string> roles,
        string refreshToken,
        DateTime now)
    {
        var accessToken = _jwtTokenService.GenerateAccessToken(user, roles.ToList());

        return new RefreshTokenResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = now.AddMinutes(AccessTokenExpirationMinutes)
        };
    }
}
