using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class SponsorshipInstallmentConfiguration : IEntityTypeConfiguration<SponsorshipInstallment>
{
    public void Configure(EntityTypeBuilder<SponsorshipInstallment> builder)
    {
        builder.Property(installment => installment.SponsorshipId)
            .IsRequired();

        builder.Property(installment => installment.InstallmentNumber)
            .IsRequired();

        builder.HasIndex(installment => new { installment.SponsorshipId, installment.InstallmentNumber })
            .IsUnique();

        builder.Property(installment => installment.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(installment => installment.DueDate)
            .IsRequired();

        builder.Property(installment => installment.ReleaseStatus)
            .IsRequired();

        builder.Property(installment => installment.ReleasedAt)
            .IsRequired(false);

        builder.HasOne(installment => installment.Sponsorship)
            .WithMany(sponsorship => sponsorship.SponsorshipInstallments)
            .HasForeignKey(installment => installment.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
