using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Family : BaseEntity
{
    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public string FamilyName { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string CaseDescription { get; set; } = string.Empty;

    public decimal? MonthlyNeedAmount { get; set; }

    public FamilyStatus Status { get; set; }

    public ICollection<Orphan> Orphans { get; set; } = new List<Orphan>();

    public ICollection<SponsorshipTarget> SponsorshipTargets { get; set; } = new List<SponsorshipTarget>();

    public ICollection<PeriodicUpdate> PeriodicUpdates { get; set; } = new List<PeriodicUpdate>();
}
