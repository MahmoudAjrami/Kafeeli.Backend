using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Payout : BaseEntity
{
    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public Guid WalletId { get; set; }

    public Wallet Wallet { get; set; } = null!;

    public Guid GuardianBankAccountId { get; set; }

    public GuardianBankAccount GuardianBankAccount { get; set; } = null!;

    public Guid? PlatformBankAccountId { get; set; }

    public PlatformBankAccount? PlatformBankAccount { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public PayoutStatus Status { get; set; }

    public DateTime ScheduledAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public string? TransactionReference { get; set; }

    public string? TransferProofPath { get; set; }

    public string? Notes { get; set; }

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
}
