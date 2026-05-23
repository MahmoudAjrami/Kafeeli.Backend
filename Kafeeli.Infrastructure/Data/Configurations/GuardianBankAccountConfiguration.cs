using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class GuardianBankAccountConfiguration : IEntityTypeConfiguration<GuardianBankAccount>
{
    public void Configure(EntityTypeBuilder<GuardianBankAccount> builder)
    {
        builder.Property(account => account.GuardianId)
            .IsRequired();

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

        builder.Property(account => account.BranchName)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(account => account.IsDefault)
            .HasDefaultValue(false);

        builder.Property(account => account.VerificationStatus)
            .IsRequired();

        builder.HasOne(account => account.Guardian)
            .WithMany(guardian => guardian.GuardianBankAccounts)
            .HasForeignKey(account => account.GuardianId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
