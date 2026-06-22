using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Guardians;

public class GuardianProfileResponse
{
    public Guid GuardianId { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? Occupation { get; set; }

    public decimal? MonthlyIncome { get; set; }

    public VerificationStatus VerificationStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
