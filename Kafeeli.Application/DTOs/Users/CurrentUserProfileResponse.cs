namespace Kafeeli.Application.DTOs.Users;

public class CurrentUserProfileResponse
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public bool IsEmailVerified { get; set; }

    public bool IsActive { get; set; }

    public List<string> Roles { get; set; } = new();

    public bool HasSponsorProfile { get; set; }

    public bool HasGuardianProfile { get; set; }

    public bool HasAdminProfile { get; set; }
}
