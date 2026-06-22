using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Sponsor : BaseEntity
{
    // Business profiles now point at ApplicationUser because Identity owns authentication users.
    // UserId stays Guid and will point to the AspNetUsers primary key after migrations are created.
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public string FirstName { get; set; } = string.Empty;

    public string FatherName { get; set; } = string.Empty;

    public string GrandfatherName { get; set; } = string.Empty;

    public string FamilyName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }

    public ICollection<Sponsorship> Sponsorships { get; set; } = new List<Sponsorship>();

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
