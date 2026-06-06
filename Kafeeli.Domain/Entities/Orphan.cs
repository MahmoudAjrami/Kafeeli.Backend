using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Orphan : BaseEntity
{
    public Guid FamilyId { get; set; }

    public Family Family { get; set; } = null!;

    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public string FirstName { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public string GrandfatherName { get; set; } = string.Empty;

    public string FamilyName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string NationalId { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }

    public string HealthStatus { get; set; } = string.Empty;

    public string EducationStatus { get; set; } = string.Empty;

    public string CaseDescription { get; set; } = string.Empty;

    public string MotherName { get; set; } = string.Empty;

    public bool IsFatherDeceased { get; set; }

    public bool IsMotherDeceased { get; set; }

    public DateTime? FatherDeathDate { get; set; }

    public DateTime? MotherDeathDate { get; set; }

    public OrphanStatus Status { get; set; }

    public ICollection<OrphanDocument> OrphanDocuments { get; set; } = new List<OrphanDocument>();

    public ICollection<SponsorshipTarget> SponsorshipTargets { get; set; } = new List<SponsorshipTarget>();

    public ICollection<PeriodicUpdate> PeriodicUpdates { get; set; } = new List<PeriodicUpdate>();
}
