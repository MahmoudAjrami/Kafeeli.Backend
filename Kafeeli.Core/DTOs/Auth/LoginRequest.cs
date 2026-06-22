using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used to log in a user.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// User email address.
    /// </summary>
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [NotBlank(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User password.
    /// </summary>
    [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
    [NotBlank(ErrorMessage = "كلمة المرور مطلوبة.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Whether the login should last longer.
    /// </summary>
    public bool RememberMe { get; set; }
}
