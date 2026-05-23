using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(payment => payment.SponsorshipId)
            .IsRequired();

        builder.Property(payment => payment.SponsorId)
            .IsRequired();

        builder.Property(payment => payment.PlatformBankAccountId)
            .IsRequired();

        builder.HasIndex(payment => payment.SponsorshipId);
        builder.HasIndex(payment => payment.SponsorId);
        builder.HasIndex(payment => payment.PaymentStatus);

        builder.Property(payment => payment.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(payment => payment.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(payment => payment.PaymentMethod)
            .IsRequired();

        builder.Property(payment => payment.PaymentProvider)
            .IsRequired();

        builder.Property(payment => payment.TransferReference)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(payment => payment.PaymentNoticePath)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(payment => payment.PaymentStatus)
            .IsRequired();

        builder.Property(payment => payment.RejectionReason)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(payment => payment.SubmittedAt)
            .IsRequired();

        builder.Property(payment => payment.ReviewedAt)
            .IsRequired(false);

        builder.Property(payment => payment.ReviewedByAdminId)
            .IsRequired(false);

        builder.Property(payment => payment.PaidAt)
            .IsRequired(false);

        builder.HasOne(payment => payment.Sponsorship)
            .WithMany(sponsorship => sponsorship.Payments)
            .HasForeignKey(payment => payment.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payment => payment.Sponsor)
            .WithMany(sponsor => sponsor.Payments)
            .HasForeignKey(payment => payment.SponsorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payment => payment.PlatformBankAccount)
            .WithMany(platformBankAccount => platformBankAccount.Payments)
            .HasForeignKey(payment => payment.PlatformBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payment => payment.ReviewedByAdmin)
            .WithMany()
            .HasForeignKey(payment => payment.ReviewedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
