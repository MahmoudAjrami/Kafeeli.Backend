namespace Kafeeli.Core.DTOs.Users;

public class CurrentUserProfileResponse
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();
}
