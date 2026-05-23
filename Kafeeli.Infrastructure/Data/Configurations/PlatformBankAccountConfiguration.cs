using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PlatformBankAccountConfiguration : IEntityTypeConfiguration<PlatformBankAccount>
{
    public void Configure(EntityTypeBuilder<PlatformBankAccount> builder)
    {
        builder.Property(account => account.BankName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(account => account.AccountHolderName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(account => account.AccountNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(account => account.IBAN)
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(account => account.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(account => account.IsActive)
            .HasDefaultValue(true);
    }
}
