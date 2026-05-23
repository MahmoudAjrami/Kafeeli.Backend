using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class AdminActionsLogConfiguration : IEntityTypeConfiguration<AdminActionsLog>
{
    public void Configure(EntityTypeBuilder<AdminActionsLog> builder)
    {
        builder.Property(log => log.AdminId)
            .IsRequired();

        builder.Property(log => log.ActionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.TargetType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.TargetId)
            .IsRequired();

        builder.Property(log => log.Description)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.HasOne(log => log.Admin)
            .WithMany(admin => admin.AdminActionsLogs)
            .HasForeignKey(log => log.AdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
