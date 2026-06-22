using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IAuthRefreshTokenService
{
    // This interface represents one responsibility: refreshing authentication tokens.
    // It follows the Interface Segregation Principle by keeping token refresh separate
    // from registration, login, email verification, and password reset work.
    // The implementation lives in Infrastructure.
    Task<Result<RefreshTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request);
}
