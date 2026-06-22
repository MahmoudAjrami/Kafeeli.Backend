using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used to reset a user password.
/// </summary>
public class ResetPasswordRequest
{
    /// <summary>
    /// Email address for the account.
    /// </summary>
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [NotBlank(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password reset token received from the email link.
    /// </summary>
    [Required(ErrorMessage = "رمز إعادة تعيين كلمة المرور مطلوب.")]
    [NotBlank(ErrorMessage = "رمز إعادة تعيين كلمة المرور مطلوب.")]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// New password value.
    /// </summary>
    [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة.")]
    [NotBlank(ErrorMessage = "كلمة المرور الجديدة مطلوبة.")]
    [MinLength(8, ErrorMessage = "كلمة المرور يجب أن تكون 8 أحرف على الأقل.")]
    [HasUppercaseLetter(ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل.")]
    [HasLowercaseLetter(ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل.")]
    [HasNumber(ErrorMessage = "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.")]
    [HasSpecialCharacter(ErrorMessage = "كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل.")]
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>
    /// New password confirmation value.
    /// </summary>
    [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
    [NotBlank(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
    [Compare(nameof(NewPassword), ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
