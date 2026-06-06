using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.HasIndex(user => user.NormalizedEmail)
            .IsUnique()
            .HasDatabaseName("EmailIndex")
            .HasFilter("[NormalizedEmail] IS NOT NULL");

        builder.HasIndex(user => user.PhoneNumber)
            .IsUnique()
            .HasFilter("[PhoneNumber] IS NOT NULL");

        builder.Property(user => user.PhoneNumber)
            .HasMaxLength(450);

        builder.Property(user => user.FirstName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.FatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.GrandfatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.FamilyName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(user => user.FullName)
            .IsRequired();
    }
}
