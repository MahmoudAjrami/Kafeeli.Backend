using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Admin : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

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
