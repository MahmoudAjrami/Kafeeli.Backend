using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class OrphanDocument : BaseEntity
{
    public Guid OrphanId { get; set; }

    public Orphan Orphan { get; set; } = null!;

    public OrphanDocumentType DocumentType { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DocumentVerificationStatus VerificationStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime UploadedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }

    public Admin? ReviewedByAdmin { get; set; }
}
