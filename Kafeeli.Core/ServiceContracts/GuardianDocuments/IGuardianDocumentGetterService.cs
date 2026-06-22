using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;

namespace Kafeeli.Core.ServiceContracts.GuardianDocuments;

public interface IGuardianDocumentGetterService
{
    Task<Result<List<GuardianDocumentResponse>>> GetCurrentGuardianDocumentsAsync(Guid userId);
}
