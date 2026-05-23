using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class Sponsor : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public string Country { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }

    public ICollection<Sponsorship> Sponsorships { get; set; } = new List<Sponsorship>();

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
}
