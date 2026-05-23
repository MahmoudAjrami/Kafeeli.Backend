using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        var superAdminExists = await context.UserRoles
            .AnyAsync(userRole => userRole.Role == UserRoleType.SuperAdmin, cancellationToken);

        if (superAdminExists)
        {
            return;
        }

        var now = DateTime.UtcNow;

        var superAdminUser = new User
        {
            Id = Guid.NewGuid(),
            FullName = "System Super Admin",
            Email = "admin@kafeeli.com",
            PhoneNumber = "+970000000000",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123456"),
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = now
        };

        superAdminUser.UserRoles.Add(new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = superAdminUser.Id,
            Role = UserRoleType.SuperAdmin,
            CreatedAt = now
        });

        superAdminUser.Admin = new Admin
        {
            Id = Guid.NewGuid(),
            UserId = superAdminUser.Id,
            AdminLevel = AdminLevel.SuperAdmin,
            Department = "System",
            JobTitle = "Super Admin",
            CanApproveGuardians = true,
            CanApproveOrphans = true,
            CanApprovePayments = true,
            CanManageAdmins = true,
            IsActive = true,
            CreatedByAdminId = null,
            CreatedAt = now
        };

        context.Users.Add(superAdminUser);

        await context.SaveChangesAsync(cancellationToken);
    }
}
