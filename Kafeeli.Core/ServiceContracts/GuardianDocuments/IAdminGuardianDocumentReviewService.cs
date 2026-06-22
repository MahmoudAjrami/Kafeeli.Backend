using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;

namespace Kafeeli.Core.ServiceContracts.GuardianDocuments;

public interface IAdminGuardianDocumentReviewService
{
    Task<Result<AdminGuardianDocumentResponse>> ApproveGuardianDocumentAsync(
        Guid adminUserId,
        Guid documentId);

    Task<Result<AdminGuardianDocumentResponse>> RejectGuardianDocumentAsync(
        Guid adminUserId,
        Guid documentId,
        string rejectionReason);
}
