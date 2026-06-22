namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Account details returned after registration. This intentionally excludes tokens.
/// </summary>
public class RegisterResponse
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();
}
