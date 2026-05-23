using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class SponsorshipConfiguration : IEntityTypeConfiguration<Sponsorship>
{
    public void Configure(EntityTypeBuilder<Sponsorship> builder)
    {
        builder.Property(sponsorship => sponsorship.SponsorId)
            .IsRequired();

        builder.Property(sponsorship => sponsorship.GuardianId)
            .IsRequired();

        builder.HasIndex(sponsorship => sponsorship.SponsorId);
        builder.HasIndex(sponsorship => sponsorship.GuardianId);
        builder.HasIndex(sponsorship => sponsorship.Status);

        builder.Property(sponsorship => sponsorship.SponsorshipType)
            .IsRequired();

        builder.Property(sponsorship => sponsorship.MonthlyAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(sponsorship => sponsorship.NumberOfMonths)
            .IsRequired();

        builder.Property(sponsorship => sponsorship.TotalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(sponsorship => sponsorship.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(sponsorship => sponsorship.StartDate)
            .IsRequired(false);

        builder.Property(sponsorship => sponsorship.EndDate)
            .IsRequired(false);

        builder.Property(sponsorship => sponsorship.Status)
            .IsRequired();

        builder.HasOne(sponsorship => sponsorship.Sponsor)
            .WithMany(sponsor => sponsor.Sponsorships)
            .HasForeignKey(sponsorship => sponsorship.SponsorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sponsorship => sponsorship.Guardian)
            .WithMany(guardian => guardian.Sponsorships)
            .HasForeignKey(sponsorship => sponsorship.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sponsorship => sponsorship.SponsorshipTarget)
            .WithOne(target => target.Sponsorship)
            .HasForeignKey<SponsorshipTarget>(target => target.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(sponsorship => sponsorship.Payments)
            .WithOne(payment => payment.Sponsorship)
            .HasForeignKey(payment => payment.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(sponsorship => sponsorship.SponsorshipInstallments)
            .WithOne(installment => installment.Sponsorship)
            .HasForeignKey(installment => installment.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(sponsorship => sponsorship.Certificate)
            .WithOne(certificate => certificate.Sponsorship)
            .HasForeignKey<Certificate>(certificate => certificate.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
