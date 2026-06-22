using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Guardians;

public class GuardianVerificationStatusResponse
{
    public Guid GuardianId { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public VerificationStatus VerificationStatus { get; set; }

    public List<RequiredGuardianDocumentStatusItem> RequiredDocuments { get; set; } = new();

    public bool IsReadyForApproval { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public Guid? ApprovedByAdminId { get; set; }

    public string? RejectionReason { get; set; }
}
