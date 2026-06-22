using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;

namespace Kafeeli.Core.ServiceContracts.Guardians;

public interface IGuardianUpdaterService
{
    Task<Result<GuardianProfileResponse>> UpdateCurrentGuardianProfileAsync(
        Guid userId,
        UpdateGuardianProfileRequest request);
}
