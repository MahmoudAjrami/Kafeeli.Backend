using Kafeeli.Domain.Common;
using Kafeeli.Domain.Enums;

namespace Kafeeli.Domain.Entities;

public class UserRole : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public UserRoleType Role { get; set; }
}
