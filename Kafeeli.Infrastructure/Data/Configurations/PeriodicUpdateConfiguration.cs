using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PeriodicUpdateConfiguration : IEntityTypeConfiguration<PeriodicUpdate>
{
    public void Configure(EntityTypeBuilder<PeriodicUpdate> builder)
    {
        builder.ToTable(tableBuilder =>
            tableBuilder.HasCheckConstraint(
                "CK_PeriodicUpdates_Target",
                "([UpdateType] = 1 AND [FamilyId] IS NOT NULL AND [OrphanId] IS NULL) OR ([UpdateType] = 2 AND [OrphanId] IS NOT NULL AND [FamilyId] IS NULL)"));

        builder.Property(update => update.GuardianId)
            .IsRequired();

        builder.Property(update => update.FamilyId)
            .IsRequired(false);

        builder.Property(update => update.OrphanId)
            .IsRequired(false);

        builder.HasIndex(update => update.GuardianId);
        builder.HasIndex(update => update.FamilyId);
        builder.HasIndex(update => update.OrphanId);
        builder.HasIndex(update => update.Status);

        builder.Property(update => update.UpdateType)
            .IsRequired();

        builder.Property(update => update.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(update => update.HealthStatus)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(update => update.EducationStatus)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(update => update.PeriodStart)
            .IsRequired();

        builder.Property(update => update.PeriodEnd)
            .IsRequired();

        builder.Property(update => update.Status)
            .IsRequired();

        builder.Property(update => update.SubmittedAt)
            .IsRequired(false);

        builder.Property(update => update.ReviewedAt)
            .IsRequired(false);

        builder.Property(update => update.ReviewedByAdminId)
            .IsRequired(false);

        builder.Property(update => update.RejectionReason)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.HasOne(update => update.Guardian)
            .WithMany(guardian => guardian.PeriodicUpdates)
            .HasForeignKey(update => update.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(update => update.Family)
            .WithMany(family => family.PeriodicUpdates)
            .HasForeignKey(update => update.FamilyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(update => update.Orphan)
            .WithMany(orphan => orphan.PeriodicUpdates)
            .HasForeignKey(update => update.OrphanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(update => update.ReviewedByAdmin)
            .WithMany()
            .HasForeignKey(update => update.ReviewedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(update => update.Attachments)
            .WithOne(attachment => attachment.PeriodicUpdate)
            .HasForeignKey(attachment => attachment.PeriodicUpdateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
