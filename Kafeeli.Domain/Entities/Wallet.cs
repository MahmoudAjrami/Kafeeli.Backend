using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class Wallet : BaseEntity
{
    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public decimal AvailableBalance { get; set; }

    public decimal LockedBalance { get; set; }

    public string Currency { get; set; } = string.Empty;

    public ICollection<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();

    public ICollection<Payout> Payouts { get; set; } = new List<Payout>();
}
