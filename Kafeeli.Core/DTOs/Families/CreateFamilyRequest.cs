using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.Families;

public class CreateFamilyRequest
{
    [NotBlank(ErrorMessage = "Family name is required.")]
    [MaxLength(150, ErrorMessage = "Family name must not exceed 150 characters.")]
    public string FamilyName { get; set; } = string.Empty;

    [NotBlank(ErrorMessage = "City is required.")]
    [MaxLength(100, ErrorMessage = "City must not exceed 100 characters.")]
    public string City { get; set; } = string.Empty;

    [NotBlank(ErrorMessage = "Address is required.")]
    [MaxLength(300, ErrorMessage = "Address must not exceed 300 characters.")]
    public string Address { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Family members count must be greater than 0.")]
    public int FamilyMembersCount { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Monthly need amount must be greater than 0.")]
    public decimal MonthlyNeedAmount { get; set; }

    public string? Description { get; set; }
}
