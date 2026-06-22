using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.GuardianDocuments;

public class AdminGuardianDocumentResponse
{
    public Guid DocumentId { get; set; }

    public Guid GuardianId { get; set; }

    public Guid GuardianUserId { get; set; }

    public string GuardianFullName { get; set; } = string.Empty;

    public string GuardianEmail { get; set; } = string.Empty;

    public GuardianDocumentType DocumentType { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public DocumentVerificationStatus VerificationStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }
}
