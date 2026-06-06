using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IAuthLoginService
{
    // This interface represents one responsibility: logging in with credentials.
    // It follows the Interface Segregation Principle so login callers do not depend
    // on registration, refresh token, email verification, or password reset methods.
    // The implementation lives in Infrastructure.
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
}
