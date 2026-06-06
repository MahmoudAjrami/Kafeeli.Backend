using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class RefreshToken : BaseEntity
{
    // Refresh tokens are tied to the Identity user while JWT refresh-token storage remains custom.
    // UserId remains Guid so it can reference ApplicationUser.Id.
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }
}
