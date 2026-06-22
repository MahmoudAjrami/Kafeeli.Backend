using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;

namespace Kafeeli.Core.ServiceContracts.GuardianDocuments;

public interface IAdminGuardianDocumentGetterService
{
    Task<Result<List<AdminGuardianDocumentResponse>>> GetPendingGuardianDocumentsAsync();
}
