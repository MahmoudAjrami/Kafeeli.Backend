using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class PlatformBankAccount : BaseEntity
{
    public string BankName { get; set; } = string.Empty;

    public string AccountHolderName { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;

    public string IBAN { get; set; } = string.Empty;

    public string Currency { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<Payout> Payouts { get; set; } = new List<Payout>();
}
