using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Auth;

namespace Kafeeli.Core.ServiceContracts.Auth;

public interface IAuthRegisterService
{
    // This interface represents one responsibility: registering a new user.
    // It follows the Interface Segregation Principle by keeping registration separate
    // from login, refresh token, email verification, and password reset work.
    // The implementation lives in Infrastructure.
    Task<Result<AuthResponse>> RegisterSponsorAsync(SponsorRegisterRequest request);

    // Guardian registration has its own DTO because guardians must provide profile data
    // such as NationalId, Address, and City during registration.
    Task<Result<AuthResponse>> RegisterGuardianAsync(GuardianRegisterRequest request);
}
