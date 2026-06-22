using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;

namespace Kafeeli.Core.ServiceContracts.Families;

public interface IFamilyCreatorService
{
    Task<Result<FamilyResponse>> CreateFamilyAsync(Guid userId, CreateFamilyRequest request);
}
