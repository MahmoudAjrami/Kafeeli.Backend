using Kafeeli.Domain.Common;

namespace Kafeeli.Domain.Entities;

public class EmailConfirmationResendRequest : BaseEntity
{
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public string Email { get; set; } = string.Empty;
}
