using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;

namespace Kafeeli.Core.ServiceContracts.Guardians;

public interface IAdminGuardianVerificationGetterService
{
    Task<Result<GuardianVerificationStatusResponse>> GetGuardianVerificationStatusAsync(Guid guardianId);
}
