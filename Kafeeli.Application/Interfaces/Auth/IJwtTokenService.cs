using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Application.Interfaces.Auth;

public interface IJwtTokenService
{
    Task<string> GenerateAccessTokenAsync(User user, IEnumerable<UserRoleType> roles);

    string GenerateRefreshToken();
}
