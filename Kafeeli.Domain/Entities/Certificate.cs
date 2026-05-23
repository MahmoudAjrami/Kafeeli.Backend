using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class Certificate : BaseEntity
{
    public Guid SponsorId { get; set; }

    public Sponsor Sponsor { get; set; } = null!;

    public Guid SponsorshipId { get; set; }

    public Sponsorship Sponsorship { get; set; } = null!;

    public string CertificateNumber { get; set; } = string.Empty;

    public string PdfPath { get; set; } = string.Empty;

    public DateTime IssuedAt { get; set; }
}
