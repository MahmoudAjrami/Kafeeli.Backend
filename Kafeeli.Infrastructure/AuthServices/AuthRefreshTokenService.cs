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

    public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        // This service follows the Single Responsibility Principle: it only refreshes tokens.
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Result<AuthResponse>.Failure("Refresh token is required.");
        }

        var now = DateTime.UtcNow;

        // The custom RefreshToken table is still used because JWT refresh-token rotation
        // is application-specific. Tokens are stored hashed, not as plain values.
        var refreshTokens = await _context.RefreshTokens
            .Include(refreshToken => refreshToken.User)
            .Where(refreshToken =>
                refreshToken.RevokedAt == null &&
                refreshToken.ExpiresAt > now)
            .ToListAsync();

        // The client sends the plain refresh token. We verify it against each stored hash.
        var matchedRefreshToken = refreshTokens
            .FirstOrDefault(refreshToken =>
                _passwordHasher.VerifyPassword(request.RefreshToken, refreshToken.TokenHash));

        if (matchedRefreshToken is null)
        {
            return Result<AuthResponse>.Failure("Invalid refresh token.");
        }

        var user = matchedRefreshToken.User;
        if (user is null || !user.IsActive)
        {
            return Result<AuthResponse>.Failure("Invalid refresh token.");
        }

        // Roles are now loaded from Identity instead of the legacy UserRoles table.
        var roles = await _userManager.GetRolesAsync(user);

        // Revoke the old token before issuing a replacement so each refresh token is single-use.
        matchedRefreshToken.RevokedAt = now;
        matchedRefreshToken.UpdatedAt = now;

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(CreateRefreshToken(matchedRefreshToken.UserId, newRefreshToken, now));
        await _context.SaveChangesAsync();

        var authResponse = CreateAuthResponse(user, roles, newRefreshToken, now);

        return Result<AuthResponse>.SuccessResult(authResponse, "Token refreshed successfully.");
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
