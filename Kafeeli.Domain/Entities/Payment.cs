using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid SponsorshipId { get; set; }

    public Sponsorship Sponsorship { get; set; } = null!;

    public Guid SponsorId { get; set; }

    public Sponsor Sponsor { get; set; } = null!;

    public Guid PlatformBankAccountId { get; set; }

    public PlatformBankAccount PlatformBankAccount { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public PaymentMethod PaymentMethod { get; set; }

    public PaymentProvider PaymentProvider { get; set; }

    public string? TransferReference { get; set; }

    public string? PaymentNoticePath { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }

    public Admin? ReviewedByAdmin { get; set; }

    public DateTime? PaidAt { get; set; }

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
}
