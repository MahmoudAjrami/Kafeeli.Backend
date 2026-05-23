using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.Property(passwordResetToken => passwordResetToken.UserId)
            .IsRequired();

        builder.Property(passwordResetToken => passwordResetToken.TokenHash)
            .IsRequired();

        builder.Property(passwordResetToken => passwordResetToken.ExpiresAt)
            .IsRequired();

        builder.Property(passwordResetToken => passwordResetToken.UsedAt)
            .IsRequired(false);

        builder.HasOne(passwordResetToken => passwordResetToken.User)
            .WithMany(user => user.PasswordResetTokens)
            .HasForeignKey(passwordResetToken => passwordResetToken.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
