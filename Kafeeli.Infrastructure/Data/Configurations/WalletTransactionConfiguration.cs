using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.Property(transaction => transaction.WalletId)
            .IsRequired();

        builder.Property(transaction => transaction.SponsorshipId)
            .IsRequired(false);

        builder.Property(transaction => transaction.PaymentId)
            .IsRequired(false);

        builder.Property(transaction => transaction.PayoutId)
            .IsRequired(false);

        builder.HasIndex(transaction => transaction.WalletId);
        builder.HasIndex(transaction => transaction.SponsorshipId);
        builder.HasIndex(transaction => transaction.PaymentId);
        builder.HasIndex(transaction => transaction.PayoutId);

        builder.Property(transaction => transaction.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(transaction => transaction.Direction)
            .IsRequired();

        builder.Property(transaction => transaction.TransactionType)
            .IsRequired();

        builder.Property(transaction => transaction.BalanceType)
            .IsRequired();

        builder.Property(transaction => transaction.BalanceBefore)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(transaction => transaction.BalanceAfter)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(transaction => transaction.Description)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.HasOne(transaction => transaction.Wallet)
            .WithMany(wallet => wallet.WalletTransactions)
            .HasForeignKey(transaction => transaction.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(transaction => transaction.Sponsorship)
            .WithMany(sponsorship => sponsorship.WalletTransactions)
            .HasForeignKey(transaction => transaction.SponsorshipId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(transaction => transaction.Payment)
            .WithMany(payment => payment.WalletTransactions)
            .HasForeignKey(transaction => transaction.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(transaction => transaction.Payout)
            .WithMany(payout => payout.WalletTransactions)
            .HasForeignKey(transaction => transaction.PayoutId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
