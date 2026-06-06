using Kafeeli.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.DTOs.Auth;

public class GuardianRegisterRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public string GrandfatherName { get; set; } = string.Empty;

    public string FamilyName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string Address { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string? Occupation { get; set; }

    public decimal? MonthlyIncome { get; set; }

}
