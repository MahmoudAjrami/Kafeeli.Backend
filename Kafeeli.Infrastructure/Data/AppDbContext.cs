using Kafeeli.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Data;

// IdentityDbContext adds the ASP.NET Core Identity tables automatically.
// ApplicationUser is Kafeeli's Identity user class, and IdentityRole<Guid>
// gives role management the same Guid key type as the user id.
public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {

    }

    public DbSet<Sponsor> Sponsors { get; set; }

    public DbSet<Guardian> Guardians { get; set; }

    public DbSet<Admin> Admins { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<EmailConfirmationResendRequest> EmailConfirmationResendRequests { get; set; }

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
        // Identity must configure its built-in tables before our custom entity configurations run.
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
