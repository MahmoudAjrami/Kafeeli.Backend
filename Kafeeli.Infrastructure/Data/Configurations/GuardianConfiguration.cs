using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kafeeli.Infrastructure.Data.Configurations;

public class GuardianConfiguration : IEntityTypeConfiguration<Guardian>
{
    public void Configure(EntityTypeBuilder<Guardian> builder)
    {
        builder.Property(guardian => guardian.UserId)
            .IsRequired();

        builder.HasIndex(guardian => guardian.UserId)
            .IsUnique();

        builder.Property(guardian => guardian.FirstName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(guardian => guardian.FatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(guardian => guardian.GrandfatherName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(guardian => guardian.FamilyName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(guardian => guardian.NationalId)
            .IsRequired(false)
            .HasMaxLength(50);

        builder.HasIndex(guardian => guardian.NationalId)
            .IsUnique()
            .HasFilter("[NationalId] IS NOT NULL");

        builder.Property(guardian => guardian.DateOfBirth)
            .IsRequired();

        builder.Property(guardian => guardian.Gender)
            .IsRequired();

        builder.Property(guardian => guardian.Address)
            .HasMaxLength(300)
            .IsRequired(false);

        builder.Property(guardian => guardian.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(guardian => guardian.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(guardian => guardian.Occupation)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(guardian => guardian.MonthlyIncome)
            .HasColumnType("decimal(18,2)")
            .IsRequired(false);

        builder.Property(guardian => guardian.FamilyMembersCount)
            .IsRequired(false);

        builder.Property(guardian => guardian.VerificationStatus)
            .IsRequired();

        builder.Property(guardian => guardian.RejectionReason)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(guardian => guardian.ApprovedAt)
            .IsRequired(false);

        builder.Property(guardian => guardian.ApprovedByAdminId)
            .IsRequired(false);

        builder.HasOne(guardian => guardian.User)
            .WithOne(user => user.Guardian)
            .HasForeignKey<Guardian>(guardian => guardian.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Admin>()
            .WithMany()
            .HasForeignKey(guardian => guardian.ApprovedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
