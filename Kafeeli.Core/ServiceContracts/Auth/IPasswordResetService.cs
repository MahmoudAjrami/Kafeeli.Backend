using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IPasswordResetService
{
    // This interface represents one responsibility group: password reset flow.
    // It follows the Interface Segregation Principle by keeping password reset
    // separate from registration, login, token refresh, and email verification.
    // The implementation lives in Infrastructure.
    Task<Result<string>> ForgotPasswordAsync(ForgotPasswordRequest request);

    Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request);
}
