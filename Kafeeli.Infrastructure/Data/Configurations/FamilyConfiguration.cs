using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class FamilyConfiguration : IEntityTypeConfiguration<Family>
{
    public void Configure(EntityTypeBuilder<Family> builder)
    {
        builder.Property(family => family.GuardianId)
            .IsRequired();

        builder.HasIndex(family => family.GuardianId);

        builder.Property(family => family.FamilyName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(family => family.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(family => family.Address)
            .HasMaxLength(300)
            .IsRequired(false);

        builder.Property(family => family.CaseDescription)
            .HasMaxLength(1500)
            .IsRequired(false);

        builder.Property(family => family.MonthlyNeedAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired(false);

        builder.Property(family => family.Status)
            .IsRequired();

        builder.HasIndex(family => family.Status);

        builder.HasOne(family => family.Guardian)
            .WithMany(guardian => guardian.Families)
            .HasForeignKey(family => family.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(family => family.Orphans)
            .WithOne(orphan => orphan.Family)
            .HasForeignKey(orphan => orphan.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
