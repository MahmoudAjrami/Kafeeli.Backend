using Kafeeli.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<UserRole> UserRoles { get; set; }

    public DbSet<Sponsor> Sponsors { get; set; }

    public DbSet<Guardian> Guardians { get; set; }

    public DbSet<Admin> Admins { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<EmailVerificationToken> EmailVerificationTokens { get; set; }

    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public DbSet<GuardianDocument> GuardianDocuments { get; set; }

    public DbSet<GuardianBankAccount> GuardianBankAccounts { get; set; }

    public DbSet<PlatformBankAccount> PlatformBankAccounts { get; set; }

    public DbSet<AdminActionsLog> AdminActionsLogs { get; set; }

    public DbSet<Notification> Notifications { get; set; }

    public DbSet<Family> Families { get; set; }

    public DbSet<Orphan> Orphans { get; set; }

    public DbSet<OrphanDocument> OrphanDocuments { get; set; }

    public DbSet<Sponsorship> Sponsorships { get; set; }

    public DbSet<SponsorshipTarget> SponsorshipTargets { get; set; }

    public DbSet<Payment> Payments { get; set; }

    public DbSet<SponsorshipInstallment> SponsorshipInstallments { get; set; }

    public DbSet<Certificate> Certificates { get; set; }

    public DbSet<Wallet> Wallets { get; set; }

    public DbSet<WalletTransaction> WalletTransactions { get; set; }

    public DbSet<Payout> Payouts { get; set; }

    public DbSet<PeriodicUpdate> PeriodicUpdates { get; set; }

    public DbSet<PeriodicUpdateAttachment> PeriodicUpdateAttachments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
