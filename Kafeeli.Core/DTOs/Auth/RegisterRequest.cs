using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Auth;

/// <summary>
/// Request used by the unified Sponsor and Guardian registration endpoint.
/// </summary>
public class RegisterRequest
{
    [NotDefault(ErrorMessage = "نوع الحساب مطلوب.")]
    [AllowedIntValues((int)RegistrationAccountType.Sponsor, (int)RegistrationAccountType.Guardian, ErrorMessage = "نوع الحساب غير صحيح.")]
    public RegistrationAccountType AccountType { get; set; }

    [Required(ErrorMessage = "الاسم الأول مطلوب.")]
    [NotBlank(ErrorMessage = "الاسم الأول مطلوب.")]
    [MaxLength(150, ErrorMessage = "الاسم الأول يجب ألا يتجاوز 150 حرفًا.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم الأب مطلوب.")]
    [NotBlank(ErrorMessage = "اسم الأب مطلوب.")]
    [MaxLength(150, ErrorMessage = "اسم الأب يجب ألا يتجاوز 150 حرفًا.")]
    public string FatherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم الجد مطلوب.")]
    [NotBlank(ErrorMessage = "اسم الجد مطلوب.")]
    [MaxLength(150, ErrorMessage = "اسم الجد يجب ألا يتجاوز 150 حرفًا.")]
    public string GrandfatherName { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم العائلة مطلوب.")]
    [NotBlank(ErrorMessage = "اسم العائلة مطلوب.")]
    [MaxLength(150, ErrorMessage = "اسم العائلة يجب ألا يتجاوز 150 حرفًا.")]
    public string FamilyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [NotBlank(ErrorMessage = "البريد الإلكتروني مطلوب.")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
    [MaxLength(256, ErrorMessage = "البريد الإلكتروني يجب ألا يتجاوز 256 حرفًا.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رقم الهاتف مطلوب.")]
    [NotBlank(ErrorMessage = "رقم الهاتف مطلوب.")]
    [RegularExpression(
        @"^\+970(59|56)\d{7}$",
        ErrorMessage = "رقم الجوال يجب أن يكون رقمًا فلسطينيًا صحيحًا بالصيغة +97056XXXXXXX أو +97059XXXXXXX.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
    [NotBlank(ErrorMessage = "كلمة المرور مطلوبة.")]
    [MinLength(8, ErrorMessage = "كلمة المرور يجب أن تكون 8 أحرف على الأقل.")]
    [HasUppercaseLetter(ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير واحد على الأقل.")]
    [HasLowercaseLetter(ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف صغير واحد على الأقل.")]
    [HasNumber(ErrorMessage = "كلمة المرور يجب أن تحتوي على رقم واحد على الأقل.")]
    [HasSpecialCharacter(ErrorMessage = "كلمة المرور يجب أن تحتوي على رمز خاص واحد على الأقل.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
    [NotBlank(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
    [Compare(nameof(Password), ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [NotDefault(ErrorMessage = "تاريخ الميلاد مطلوب.")]
    [NotBeforeDate(1920, 1, 1, ErrorMessage = "تاريخ الميلاد يجب ألا يكون قبل 01/01/1920.")]
    [NotFutureDate(ErrorMessage = "تاريخ الميلاد غير صحيح.")]
    public DateTime DateOfBirth { get; set; }

    [NotDefault(ErrorMessage = "الجنس مطلوب.")]
    [AllowedIntValues((int)Gender.Male, (int)Gender.Female, ErrorMessage = "الجنس غير صحيح.")]
    public Gender Gender { get; set; }

    [Required(ErrorMessage = "المدينة مطلوبة.")]
    [NotBlank(ErrorMessage = "المدينة مطلوبة.")]
    [MaxLength(100, ErrorMessage = "المدينة يجب ألا تتجاوز 100 حرف.")]
    [RegularExpression(
        @"^(بيت لاهيا|بيت حانون|جباليا|غزة|دير البلح|نصيرات|خانيونس|رفح)$",
        ErrorMessage = "المدينة غير صحيحة.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "الدولة مطلوبة.")]
    [NotBlank(ErrorMessage = "الدولة مطلوبة.")]
    [MaxLength(100, ErrorMessage = "الدولة يجب ألا تتجاوز 100 حرف.")]
    [RegularExpression(@"^فلسطين$", ErrorMessage = "الدولة غير صحيحة.")]
    public string Country { get; set; } = string.Empty;
}
