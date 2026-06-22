using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class SponsorConfiguration : IEntityTypeConfiguration<Sponsor>
{
    public void Configure(EntityTypeBuilder<Sponsor> builder)
    {
        builder.Property(sponsor => sponsor.UserId)
            .IsRequired();

        builder.HasIndex(sponsor => sponsor.UserId)
            .IsUnique();

        builder.Property(sponsor => sponsor.FirstName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sponsor => sponsor.FatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sponsor => sponsor.GrandfatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sponsor => sponsor.FamilyName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(sponsor => sponsor.DateOfBirth)
            .IsRequired();

        builder.Property(sponsor => sponsor.Gender)
            .IsRequired();

        builder.Property(sponsor => sponsor.City)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(sponsor => sponsor.Country)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(sponsor => sponsor.ProfileImagePath)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.HasOne(sponsor => sponsor.User)
            .WithOne(user => user.Sponsor)
            .HasForeignKey<Sponsor>(sponsor => sponsor.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
