using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PayoutConfiguration : IEntityTypeConfiguration<Payout>
{
    public void Configure(EntityTypeBuilder<Payout> builder)
    {
        builder.Property(payout => payout.GuardianId)
            .IsRequired();

        builder.Property(payout => payout.WalletId)
            .IsRequired();

        builder.Property(payout => payout.GuardianBankAccountId)
            .IsRequired();

        builder.Property(payout => payout.PlatformBankAccountId)
            .IsRequired(false);

        builder.HasIndex(payout => payout.GuardianId);
        builder.HasIndex(payout => payout.WalletId);
        builder.HasIndex(payout => payout.Status);

        builder.Property(payout => payout.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(payout => payout.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(payout => payout.Status)
            .IsRequired();

        builder.Property(payout => payout.ScheduledAt)
            .IsRequired();

        builder.Property(payout => payout.ProcessedAt)
            .IsRequired(false);

        builder.Property(payout => payout.PaidAt)
            .IsRequired(false);

        builder.Property(payout => payout.TransactionReference)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(payout => payout.TransferProofPath)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(payout => payout.Notes)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.HasOne(payout => payout.Guardian)
            .WithMany(guardian => guardian.Payouts)
            .HasForeignKey(payout => payout.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payout => payout.Wallet)
            .WithMany(wallet => wallet.Payouts)
            .HasForeignKey(payout => payout.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payout => payout.GuardianBankAccount)
            .WithMany(account => account.Payouts)
            .HasForeignKey(payout => payout.GuardianBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(payout => payout.PlatformBankAccount)
            .WithMany(account => account.Payouts)
            .HasForeignKey(payout => payout.PlatformBankAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
