namespace Kafeeli.Domain.Enums;

public enum WalletTransactionType
{
    CreditToAvailable = 1,
    CreditToLocked = 2,
    ReleaseLockedToAvailable = 3,
    DebitForPayout = 4,
    ManualAdjustment = 5,
    Refund = 6
}
