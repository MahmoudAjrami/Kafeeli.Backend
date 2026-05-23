using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class AdminActionsLog : BaseEntity
{
    public Guid AdminId { get; set; }

    public Admin Admin { get; set; } = null!;

    public string ActionType { get; set; } = string.Empty;

    public string TargetType { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public string Description { get; set; } = string.Empty;
}
