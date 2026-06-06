using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class OrphanConfiguration : IEntityTypeConfiguration<Orphan>
{
    public void Configure(EntityTypeBuilder<Orphan> builder)
    {
        builder.Property(orphan => orphan.FamilyId)
            .IsRequired();

        builder.Property(orphan => orphan.GuardianId)
            .IsRequired();

        builder.HasIndex(orphan => orphan.FamilyId);
        builder.HasIndex(orphan => orphan.GuardianId);

        builder.Property(orphan => orphan.FirstName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(orphan => orphan.FatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(orphan => orphan.GrandfatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(orphan => orphan.FamilyName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(orphan => orphan.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(orphan => orphan.DateOfBirth)
            .IsRequired();

        builder.Property(orphan => orphan.Gender)
            .IsRequired();

        builder.Property(orphan => orphan.NationalId)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(orphan => orphan.ProfileImagePath)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(orphan => orphan.HealthStatus)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(orphan => orphan.EducationStatus)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(orphan => orphan.CaseDescription)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(orphan => orphan.MotherName)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(orphan => orphan.IsFatherDeceased)
            .IsRequired();

        builder.Property(orphan => orphan.IsMotherDeceased)
            .IsRequired();

        builder.Property(orphan => orphan.FatherDeathDate)
            .IsRequired(false);

        builder.Property(orphan => orphan.MotherDeathDate)
            .IsRequired(false);

        builder.Property(orphan => orphan.Status)
            .IsRequired();

        builder.HasIndex(orphan => orphan.Status);

        builder.HasOne(orphan => orphan.Family)
            .WithMany(family => family.Orphans)
            .HasForeignKey(orphan => orphan.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(orphan => orphan.Guardian)
            .WithMany(guardian => guardian.Orphans)
            .HasForeignKey(orphan => orphan.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
