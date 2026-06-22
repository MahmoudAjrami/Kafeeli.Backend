using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IEmailVerificationService
{
    // This interface represents one responsibility: email verification.
    // It follows the Interface Segregation Principle by keeping this use case
    // separate from login, registration, token refresh, and password reset.
    // The implementation lives in Infrastructure.
    Task<Result<bool>> SendEmailConfirmationAsync(SendEmailConfirmationRequest request);

    Task<Result<bool>> SendInitialEmailConfirmationAsync(SendEmailConfirmationRequest request);

    Task<Result<bool>> VerifyEmailAsync(VerifyEmailRequest request);
}
