using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PeriodicUpdateAttachmentConfiguration : IEntityTypeConfiguration<PeriodicUpdateAttachment>
{
    public void Configure(EntityTypeBuilder<PeriodicUpdateAttachment> builder)
    {
        builder.Property(attachment => attachment.PeriodicUpdateId)
            .IsRequired();

        builder.Property(attachment => attachment.FileType)
            .IsRequired();

        builder.Property(attachment => attachment.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(attachment => attachment.StoredFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(attachment => attachment.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(attachment => attachment.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(attachment => attachment.FileSizeBytes)
            .IsRequired();

        builder.Property(attachment => attachment.UploadedAt)
            .IsRequired();

        builder.HasOne(attachment => attachment.PeriodicUpdate)
            .WithMany(update => update.Attachments)
            .HasForeignKey(attachment => attachment.PeriodicUpdateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
