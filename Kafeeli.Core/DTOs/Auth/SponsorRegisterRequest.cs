using Kafeeli.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.DTOs.Auth;

public class SponsorRegisterRequest
{
    public string FirstName { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public string GrandfatherName { get; set; } = string.Empty;

    public string FamilyName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // for mvp Palestine only
    public string Country { get; set; } = "Palestine";

    public string PhoneNumber { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;

}
