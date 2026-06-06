using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Kafeeli.Core.ServiceContracts.Auth;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Kafeeli.Infrastructure.Auth;

public class JwtTokenService : IJwtTokenService
{
    // A short signing key is easier to guess, so we enforce a minimum length before creating tokens.
    private const int MinimumSecretKeyLength = 32;
    private readonly JwtOptions _jwtOptions;

    public JwtTokenService(IOptions<JwtOptions> jwtOptions)
    {
        // IOptions<T> gives us the Jwt section that was bound from appsettings.json.
        _jwtOptions = jwtOptions.Value;
    }

    public string GenerateAccessToken(ApplicationUser user, IEnumerable<string> roles)
    {
        ValidateSecretKey();

        // ApplicationUser is the Identity user used for JWT claims.
        // NameIdentifier stores ApplicationUser.Id so controllers can find the current user later.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.FullName)
        };

        // Roles come from Identity role names. ASP.NET Core reads ClaimTypes.Role
        // when [Authorize(Roles = "...")] is used on a controller or action.
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // The signing key proves that this API created the token. Token validation checks this key
        // before trusting the claims inside the JWT.
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        // Expiration limits how long the access token can be used before the client must refresh it.
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return accessToken;
    }

    public string GenerateRefreshToken()
    {
        // Refresh token generation is separate from access token generation because refresh
        // token rotation is stored and validated by Kafeeli's custom RefreshToken entity.
        // Refresh tokens must be hard to guess. RandomNumberGenerator creates cryptographically
        // strong random bytes instead of predictable values.
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    private void ValidateSecretKey()
    {
        // Fail fast during token creation if JWT settings are missing or unsafe.
        if (string.IsNullOrWhiteSpace(_jwtOptions.SecretKey) ||
            Encoding.UTF8.GetByteCount(_jwtOptions.SecretKey) < MinimumSecretKeyLength)
        {
            throw new InvalidOperationException(
                $"JWT SecretKey must be at least {MinimumSecretKeyLength} bytes long.");
        }
    }
}
