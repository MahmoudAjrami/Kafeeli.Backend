namespace Kafeeli.Application.DTOs.Sponsors;

public class SponsorProfileResponse
{
    public Guid SponsorId { get; set; }

    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string? Country { get; set; }

    public string? ProfileImagePath { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
