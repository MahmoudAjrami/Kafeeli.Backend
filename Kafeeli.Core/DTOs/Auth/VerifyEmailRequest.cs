using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used to verify a user's email address.
/// </summary>
public class VerifyEmailRequest
{
    /// <summary>
    /// User identifier.
    /// </summary>
    [Required(ErrorMessage = "معرّف المستخدم مطلوب.")]
    [NotBlank(ErrorMessage = "معرّف المستخدم مطلوب.")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Email confirmation token received from the email link.
    /// </summary>
    [Required(ErrorMessage = "رمز التحقق مطلوب.")]
    [NotBlank(ErrorMessage = "رمز التحقق مطلوب.")]
    public string Token { get; set; } = string.Empty;
}
