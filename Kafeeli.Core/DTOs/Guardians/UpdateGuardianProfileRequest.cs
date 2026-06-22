using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Core.DTOs.Guardians;

public class UpdateGuardianProfileRequest
{
    [NotDefault(ErrorMessage = "Date of birth is required.")]
    [NotBeforeDate(1920, 1, 1, ErrorMessage = "تاريخ الميلاد يجب ألا يكون قبل 01/01/1920.")]
    public DateTime DateOfBirth { get; set; }

    [AllowedIntValues((int)Gender.Male, (int)Gender.Female, ErrorMessage = "Gender is required.")]
    public Gender Gender { get; set; }

    [NotBlank(ErrorMessage = "City is required.")]
    public string City { get; set; } = string.Empty;

    [NotBlank(ErrorMessage = "Country is required.")]
    public string Country { get; set; } = string.Empty;

    public string? Address { get; set; }

    public string? Occupation { get; set; }

    public decimal? MonthlyIncome { get; set; }
}
