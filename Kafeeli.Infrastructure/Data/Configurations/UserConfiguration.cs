using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(user => user.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(user => user.PasswordHash)
            .IsRequired();

        builder.Property(user => user.IsEmailVerified)
            .HasDefaultValue(false);

        builder.Property(user => user.IsActive)
            .HasDefaultValue(true);

        builder.Property(user => user.CreatedAt)
            .IsRequired();

        builder.Property(user => user.UpdatedAt)
            .IsRequired(false);

        builder.HasMany(user => user.UserRoles)
            .WithOne(userRole => userRole.User)
            .HasForeignKey(userRole => userRole.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(user => user.Sponsor)
            .WithOne(sponsor => sponsor.User)
            .HasForeignKey<Sponsor>(sponsor => sponsor.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(user => user.Guardian)
            .WithOne(guardian => guardian.User)
            .HasForeignKey<Guardian>(guardian => guardian.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(user => user.Admin)
            .WithOne(admin => admin.User)
            .HasForeignKey<Admin>(admin => admin.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.RefreshTokens)
            .WithOne(refreshToken => refreshToken.User)
            .HasForeignKey(refreshToken => refreshToken.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.EmailVerificationTokens)
            .WithOne(emailVerificationToken => emailVerificationToken.User)
            .HasForeignKey(emailVerificationToken => emailVerificationToken.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.PasswordResetTokens)
            .WithOne(passwordResetToken => passwordResetToken.User)
            .HasForeignKey(passwordResetToken => passwordResetToken.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(user => user.Notifications)
            .WithOne(notification => notification.User)
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
