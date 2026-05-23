using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class GuardianDocumentConfiguration : IEntityTypeConfiguration<GuardianDocument>
{
    public void Configure(EntityTypeBuilder<GuardianDocument> builder)
    {
        builder.Property(document => document.GuardianId)
            .IsRequired();

        builder.Property(document => document.DocumentType)
            .IsRequired();

        builder.Property(document => document.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(document => document.StoredFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(document => document.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(document => document.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(document => document.FileSizeBytes)
            .IsRequired();

        builder.Property(document => document.VerificationStatus)
            .IsRequired();

        builder.Property(document => document.RejectionReason)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(document => document.UploadedAt)
            .IsRequired();

        builder.Property(document => document.ReviewedAt)
            .IsRequired(false);

        builder.Property(document => document.ReviewedByAdminId)
            .IsRequired(false);

        builder.HasOne(document => document.Guardian)
            .WithMany(guardian => guardian.GuardianDocuments)
            .HasForeignKey(document => document.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(document => document.ReviewedByAdmin)
            .WithMany()
            .HasForeignKey(document => document.ReviewedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
