using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Families;

public class FamilyResponse
{
    public Guid FamilyId { get; set; }

    public Guid GuardianId { get; set; }

    public string FamilyName { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public int FamilyMembersCount { get; set; }

    public decimal MonthlyNeedAmount { get; set; }

    public string? Description { get; set; }

    public FamilyStatus Status { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
