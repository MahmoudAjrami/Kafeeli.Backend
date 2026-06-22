using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;
using Kafeeli.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Kafeeli.Api.Requests.GuardianDocuments;

public class UploadGuardianDocumentRequest
{
    [NotDefault(ErrorMessage = "Document type is required.")]
    [AllowedIntValues(
        (int)GuardianDocumentType.NationalIdFront,
        (int)GuardianDocumentType.NationalIdBack,
        (int)GuardianDocumentType.GuardianshipProof,
        (int)GuardianDocumentType.SelfieVideoWithId,
        (int)GuardianDocumentType.BankProof,
        (int)GuardianDocumentType.AddressProof,
        (int)GuardianDocumentType.PersonalPhoto,
        (int)GuardianDocumentType.Other,
        ErrorMessage = "Document type is invalid.")]
    public GuardianDocumentType DocumentType { get; set; }

    [Required(ErrorMessage = "File is required.")]
    public IFormFile File { get; set; } = null!;
}
