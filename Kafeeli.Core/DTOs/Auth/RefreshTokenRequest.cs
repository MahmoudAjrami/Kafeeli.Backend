using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used to refresh an access token.
/// </summary>
public class RefreshTokenRequest
{
    /// <summary>
    /// Refresh token value.
    /// </summary>
    [Required(ErrorMessage = "رمز التحديث مطلوب.")]
    [NotBlank(ErrorMessage = "رمز التحديث مطلوب.")]
    public string RefreshToken { get; set; } = string.Empty;
}
