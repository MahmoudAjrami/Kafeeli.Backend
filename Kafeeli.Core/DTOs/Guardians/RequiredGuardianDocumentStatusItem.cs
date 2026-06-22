using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Guardians;

public class RequiredGuardianDocumentStatusItem
{
    public GuardianDocumentType DocumentType { get; set; }

    public bool IsUploaded { get; set; }

    public bool IsApproved { get; set; }

    public DocumentVerificationStatus? LatestDocumentStatus { get; set; }

    public Guid? LatestDocumentId { get; set; }

    public DateTime? LatestUploadedAt { get; set; }

    public string? RejectionReason { get; set; }
}
