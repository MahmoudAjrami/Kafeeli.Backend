using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class GuardianBankAccount : BaseEntity
{
    public Guid GuardianId { get; set; }

    public Guardian Guardian { get; set; } = null!;

    public string BankName { get; set; } = string.Empty;

    public string AccountHolderName { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;

    public string IBAN { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public VerificationStatus VerificationStatus { get; set; }

    public ICollection<Payout> Payouts { get; set; } = new List<Payout>();
}
