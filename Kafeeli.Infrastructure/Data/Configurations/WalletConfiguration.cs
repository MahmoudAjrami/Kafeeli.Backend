using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.Property(wallet => wallet.GuardianId)
            .IsRequired();

        builder.HasIndex(wallet => wallet.GuardianId)
            .IsUnique();

        builder.Property(wallet => wallet.AvailableBalance)
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(wallet => wallet.LockedBalance)
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0m)
            .IsRequired();

        builder.Property(wallet => wallet.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.HasOne(wallet => wallet.Guardian)
            .WithOne(guardian => guardian.Wallet)
            .HasForeignKey<Wallet>(wallet => wallet.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(wallet => wallet.WalletTransactions)
            .WithOne(transaction => transaction.Wallet)
            .HasForeignKey(transaction => transaction.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(wallet => wallet.Payouts)
            .WithOne(payout => payout.Wallet)
            .HasForeignKey(payout => payout.WalletId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
