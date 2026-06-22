namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Token details returned after a successful refresh-token rotation.
/// </summary>
public class RefreshTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
