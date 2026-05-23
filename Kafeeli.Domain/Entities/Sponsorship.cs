using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Sponsorship : BaseEntity
{
    public Guid SponsorId { get; set; }

    public Sponsor Sponsor { get; set; } = null!;

    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public SponsorshipType SponsorshipType { get; set; }

    public decimal MonthlyAmount { get; set; }

    public int NumberOfMonths { get; set; }

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public SponsorshipStatus Status { get; set; }

    public SponsorshipTarget SponsorshipTarget { get; set; } = null!;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<SponsorshipInstallment> SponsorshipInstallments { get; set; } = new List<SponsorshipInstallment>();

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();

    public Certificate? Certificate { get; set; }
}
