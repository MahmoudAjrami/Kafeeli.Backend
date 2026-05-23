using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class EmailVerificationTokenConfiguration : IEntityTypeConfiguration<EmailVerificationToken>
{
    public void Configure(EntityTypeBuilder<EmailVerificationToken> builder)
    {
        builder.Property(emailVerificationToken => emailVerificationToken.UserId)
            .IsRequired();

        builder.Property(emailVerificationToken => emailVerificationToken.TokenHash)
            .IsRequired();

        builder.Property(emailVerificationToken => emailVerificationToken.ExpiresAt)
            .IsRequired();

        builder.Property(emailVerificationToken => emailVerificationToken.UsedAt)
            .IsRequired(false);

        builder.HasOne(emailVerificationToken => emailVerificationToken.User)
            .WithMany(user => user.EmailVerificationTokens)
            .HasForeignKey(emailVerificationToken => emailVerificationToken.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
