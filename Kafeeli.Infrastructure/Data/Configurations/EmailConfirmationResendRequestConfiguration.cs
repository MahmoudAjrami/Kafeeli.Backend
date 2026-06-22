using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class EmailConfirmationResendRequestConfiguration : IEntityTypeConfiguration<EmailConfirmationResendRequest>
{
    public void Configure(EntityTypeBuilder<EmailConfirmationResendRequest> builder)
    {
        builder.Property(request => request.UserId)
            .IsRequired();

        builder.Property(request => request.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(request => request.CreatedAt)
            .IsRequired();

        builder.HasIndex(request => request.Email);

        builder.HasIndex(request => new { request.Email, request.CreatedAt });

        builder.HasOne(request => request.User)
            .WithMany(user => user.EmailConfirmationResendRequests)
            .HasForeignKey(request => request.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
