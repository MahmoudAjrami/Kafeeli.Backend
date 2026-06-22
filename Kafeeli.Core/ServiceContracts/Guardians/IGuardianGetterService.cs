using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;

namespace Kafeeli.Core.ServiceContracts.Guardians;

public interface IGuardianGetterService
{
    Task<Result<GuardianProfileResponse>> GetCurrentGuardianProfileAsync(Guid userId);
}
