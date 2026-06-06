using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class Notification : BaseEntity
{
    // Notifications belong to the Identity user account.
    // UserId remains Guid so it can reference ApplicationUser.Id.
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    public bool IsRead { get; set; }
}
