using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class WalletTransaction : BaseEntity
{
    public Guid WalletId { get; set; }

    public Wallet Wallet { get; set; } = null!;

    public Guid? SponsorshipId { get; set; }

    public Sponsorship? Sponsorship { get; set; }

    public Guid? PaymentId { get; set; }

    public Payment? Payment { get; set; }

    public Guid? PayoutId { get; set; }

    public Payout? Payout { get; set; }

    public decimal Amount { get; set; }

    public WalletTransactionDirection Direction { get; set; }

    public WalletTransactionType TransactionType { get; set; }

    public WalletBalanceType BalanceType { get; set; }

    public decimal BalanceBefore { get; set; }

    public decimal BalanceAfter { get; set; }

    public string Description { get; set; } = string.Empty;
}
