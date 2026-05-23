using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class SponsorshipTargetConfiguration : IEntityTypeConfiguration<SponsorshipTarget>
{
    public void Configure(EntityTypeBuilder<SponsorshipTarget> builder)
    {
        builder.ToTable(tableBuilder =>
            tableBuilder.HasCheckConstraint(
                "CK_SponsorshipTargets_Target",
                "([TargetType] = 1 AND [OrphanId] IS NOT NULL AND [FamilyId] IS NULL) OR ([TargetType] = 2 AND [FamilyId] IS NOT NULL AND [OrphanId] IS NULL)"));

        builder.Property(target => target.SponsorshipId)
            .IsRequired();

        builder.HasIndex(target => target.SponsorshipId)
            .IsUnique();

        builder.Property(target => target.TargetType)
            .IsRequired();

        builder.Property(target => target.OrphanId)
            .IsRequired(false);

        builder.Property(target => target.FamilyId)
            .IsRequired(false);

        builder.HasOne(target => target.Sponsorship)
            .WithOne(sponsorship => sponsorship.SponsorshipTarget)
            .HasForeignKey<SponsorshipTarget>(target => target.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(target => target.Orphan)
            .WithMany(orphan => orphan.SponsorshipTargets)
            .HasForeignKey(target => target.OrphanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(target => target.Family)
            .WithMany(family => family.SponsorshipTargets)
            .HasForeignKey(target => target.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
