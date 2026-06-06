using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Admin : BaseEntity
{
    // Admin is a Kafeeli business profile linked to the Identity authentication user.
    // UserId stays Guid and will point to AspNetUsers in the Identity-backed schema.
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public AdminLevel AdminLevel { get; set; }

    public string Department { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public bool CanApproveGuardians { get; set; }

    public bool CanApproveOrphans { get; set; }

    public bool CanApprovePayments { get; set; }

    public bool CanManageAdmins { get; set; }

    public bool IsActive { get; set; }

    public Guid? CreatedByAdminId { get; set; }

    public Admin? CreatedByAdmin { get; set; }

    public ICollection<AdminActionsLog> AdminActionsLogs { get; set; } = new List<AdminActionsLog>();
}
