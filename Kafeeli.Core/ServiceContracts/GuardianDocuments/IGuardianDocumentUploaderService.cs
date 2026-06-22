using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.ServiceContracts.GuardianDocuments;

public interface IGuardianDocumentUploaderService
{
    Task<Result<GuardianDocumentResponse>> UploadCurrentGuardianDocumentAsync(
        Guid userId,
        GuardianDocumentType documentType,
        Stream fileStream,
        string originalFileName,
        string contentType,
        long fileSize);
}
