using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class SponsorshipInstallment : BaseEntity
{
    public Guid SponsorshipId { get; set; }

    public Sponsorship Sponsorship { get; set; } = null!;

    public int InstallmentNumber { get; set; }

    public decimal Amount { get; set; }

    public DateTime DueDate { get; set; }

    public InstallmentReleaseStatus ReleaseStatus { get; set; }

    public DateTime? ReleasedAt { get; set; }
}
