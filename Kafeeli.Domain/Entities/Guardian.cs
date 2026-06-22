using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Guardian : BaseEntity
{
    // Business profiles now point at ApplicationUser because Identity owns authentication users.
    // UserId stays Guid and will point to the AspNetUsers primary key after migrations are created.
        public Guid UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public string FirstName { get; set; } = string.Empty;

        public string FatherName { get; set; } = string.Empty;

        public string GrandfatherName { get; set; } = string.Empty;

        public string FamilyName { get; set; } = string.Empty;

        public string? NationalId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public string? Address { get; set; }

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string? Occupation { get; set; }

        public decimal? MonthlyIncome { get; set; }

        public int? FamilyMembersCount { get; set; }

        public VerificationStatus VerificationStatus { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public Guid? ApprovedByAdminId { get; set; }

        public ICollection<GuardianDocument> GuardianDocuments { get; set; } = new List<GuardianDocument>();

        public ICollection<GuardianBankAccount> GuardianBankAccounts { get; set; } = new List<GuardianBankAccount>();

        public ICollection<Family> Families { get; set; } = new List<Family>();

        public ICollection<Orphan> Orphans { get; set; } = new List<Orphan>();

        public ICollection<Sponsorship> Sponsorships { get; set; } = new List<Sponsorship>();

        public ICollection<PeriodicUpdate> PeriodicUpdates { get; set; } = new List<PeriodicUpdate>();

        public Wallet? Wallet { get; set; }

        public ICollection<Payout> Payouts { get; set; } = new List<Payout>();
}
