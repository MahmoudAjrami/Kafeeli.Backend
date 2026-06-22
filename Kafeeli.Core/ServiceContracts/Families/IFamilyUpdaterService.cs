using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;

namespace Kafeeli.Core.ServiceContracts.Families;

public interface IFamilyUpdaterService
{
    Task<Result<FamilyResponse>> UpdateCurrentGuardianFamilyAsync(
        Guid userId,
        Guid familyId,
        UpdateFamilyRequest request);
}
