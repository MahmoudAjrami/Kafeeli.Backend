using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used to send an email confirmation link.
/// </summary>
public class SendEmailConfirmationRequest
{
    /// <summary>
    /// Email address for the account.
    /// </summary>
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [NotBlank(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
    public string Email { get; set; } = string.Empty;
}
