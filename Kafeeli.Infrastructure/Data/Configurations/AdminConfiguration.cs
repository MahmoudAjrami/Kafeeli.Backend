using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.Property(admin => admin.UserId)
            .IsRequired();

        builder.HasIndex(admin => admin.UserId)
            .IsUnique();

        builder.Property(admin => admin.AdminLevel)
            .IsRequired();

        builder.Property(admin => admin.Department)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(admin => admin.JobTitle)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(admin => admin.CanApproveGuardians)
            .HasDefaultValue(false);

        builder.Property(admin => admin.CanApproveOrphans)
            .HasDefaultValue(false);

        builder.Property(admin => admin.CanApprovePayments)
            .HasDefaultValue(false);

        builder.Property(admin => admin.CanManageAdmins)
            .HasDefaultValue(false);

        builder.Property(admin => admin.IsActive)
            .HasDefaultValue(true);

        builder.Property(admin => admin.CreatedByAdminId)
            .IsRequired(false);

        builder.HasOne(admin => admin.User)
            .WithOne(user => user.Admin)
            .HasForeignKey<Admin>(admin => admin.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(admin => admin.CreatedByAdmin)
            .WithMany()
            .HasForeignKey(admin => admin.CreatedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
