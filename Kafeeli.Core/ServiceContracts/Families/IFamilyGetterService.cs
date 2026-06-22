using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;

namespace Kafeeli.Core.ServiceContracts.Families;

public interface IFamilyGetterService
{
    Task<Result<List<FamilyResponse>>> GetCurrentGuardianFamiliesAsync(Guid userId);

    Task<Result<FamilyResponse>> GetCurrentGuardianFamilyByIdAsync(Guid userId, Guid familyId);
}
