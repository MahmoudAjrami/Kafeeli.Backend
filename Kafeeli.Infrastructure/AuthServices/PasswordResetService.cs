using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;
using Kafeeli.Core.ServiceContracts.Auth;

namespace Kafeeli.Infrastructure.Auth;

public class PasswordResetService : IPasswordResetService
{
    public Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        // Placeholder service kept separate because forgot/reset password is its own use case group.
        return Task.FromResult(Result<bool>.Failure("This feature is not implemented yet."));
    }

    public Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        // The current behavior is preserved until the password reset feature is implemented.
        return Task.FromResult(Result<bool>.Failure("This feature is not implemented yet."));
    }
}
