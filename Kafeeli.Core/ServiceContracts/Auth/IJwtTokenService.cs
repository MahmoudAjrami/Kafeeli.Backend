using Kafeeli.Domain.Entities;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IJwtTokenService
{
    // Creates the short-lived JWT access token used by protected API endpoints.
    string GenerateAccessToken(ApplicationUser user, IEnumerable<string> roles);

    // Creates the long random token used to request new access tokens.
    string GenerateRefreshToken();
}
