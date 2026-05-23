namespace Kafeeli.Domain.Enums;

public enum PaymentStatus
{
    PendingAdminApproval = 1,
    Approved = 2,
    Rejected = 3,
    Failed = 4,
    Refunded = 5
}
