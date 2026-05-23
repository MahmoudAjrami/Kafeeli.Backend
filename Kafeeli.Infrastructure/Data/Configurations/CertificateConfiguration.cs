using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class CertificateConfiguration : IEntityTypeConfiguration<Certificate>
{
    public void Configure(EntityTypeBuilder<Certificate> builder)
    {
        builder.Property(certificate => certificate.SponsorId)
            .IsRequired();

        builder.Property(certificate => certificate.SponsorshipId)
            .IsRequired();

        builder.Property(certificate => certificate.CertificateNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(certificate => certificate.CertificateNumber)
            .IsUnique();

        builder.HasIndex(certificate => certificate.SponsorshipId)
            .IsUnique();

        builder.Property(certificate => certificate.PdfPath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(certificate => certificate.IssuedAt)
            .IsRequired();

        builder.HasOne(certificate => certificate.Sponsor)
            .WithMany(sponsor => sponsor.Certificates)
            .HasForeignKey(certificate => certificate.SponsorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(certificate => certificate.Sponsorship)
            .WithOne(sponsorship => sponsorship.Certificate)
            .HasForeignKey<Certificate>(certificate => certificate.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
