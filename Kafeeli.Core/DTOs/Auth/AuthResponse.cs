namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Authentication details returned after successful login.
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// JWT access token used to call protected endpoints.
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Token used to request a new access token.
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Date and time when the access token expires.
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// User identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// User full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// User email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Roles assigned to the user.
    /// </summary>
    public List<string> Roles { get; set; } = new();
}
