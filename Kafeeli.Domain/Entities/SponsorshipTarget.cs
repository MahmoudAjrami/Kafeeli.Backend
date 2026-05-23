using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class SponsorshipTarget : BaseEntity
{
    public Guid SponsorshipId { get; set; }

    public Sponsorship Sponsorship { get; set; } = null!;

    public SponsorshipTargetType TargetType { get; set; }

    public Guid? OrphanId { get; set; }

    public Orphan? Orphan { get; set; }

    public Guid? FamilyId { get; set; }

    public Family? Family { get; set; }
}
