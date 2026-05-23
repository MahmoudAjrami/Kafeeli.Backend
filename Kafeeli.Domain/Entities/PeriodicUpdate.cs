using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class PeriodicUpdate : BaseEntity
{
    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public Guid? FamilyId { get; set; }

    public Family? Family { get; set; }

    public Guid? OrphanId { get; set; }

    public Orphan? Orphan { get; set; }

    public PeriodicUpdateType UpdateType { get; set; }

    public string Description { get; set; } = string.Empty;

    public string HealthStatus { get; set; } = string.Empty;

    public string EducationStatus { get; set; } = string.Empty;

    public DateTime PeriodStart { get; set; }

    public DateTime PeriodEnd { get; set; }

    public PeriodicUpdateStatus Status { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }

    public Admin? ReviewedByAdmin { get; set; }

    public string? RejectionReason { get; set; }

    public ICollection<PeriodicUpdateAttachment> Attachments { get; set; } = new List<PeriodicUpdateAttachment>();
}
