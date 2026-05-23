using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class PeriodicUpdateAttachment : BaseEntity
{
    public Guid PeriodicUpdateId { get; set; }

    public PeriodicUpdate PeriodicUpdate { get; set; } = null!;

    public PeriodicUpdateAttachmentType FileType { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; }
}
