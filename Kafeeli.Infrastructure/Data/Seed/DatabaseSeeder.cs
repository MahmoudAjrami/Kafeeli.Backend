using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    private static readonly string[] RequiredRoles =
    {
        "Sponsor",
        "Guardian",
        "Admin",
        "SuperAdmin"
    };

    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        CancellationToken cancellationToken = default)
    {
        // RoleManager creates Identity roles. These replace legacy custom role rows
        // for authorization checks such as [Authorize(Roles = "SuperAdmin")].
        await EnsureRolesExistAsync(roleManager);

        var user = await EnsureSuperAdminUserExistsAsync(userManager);

        // Admin is an app-specific profile linked to ApplicationUser by UserId.
        await EnsureSuperAdminProfileExistsAsync(context, user, cancellationToken);
    }

    private static async Task EnsureRolesExistAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var roleName in RequiredRoles)
        {
            var roleExists = await roleManager.RoleExistsAsync(roleName);

            if (roleExists)
            {
                continue;
            }

            var createRoleResult = await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));

            if (!createRoleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create Identity role '{roleName}': {FormatIdentityErrors(createRoleResult)}");
            }
        }
    }

    private static async Task<ApplicationUser> EnsureSuperAdminUserExistsAsync(
        UserManager<ApplicationUser> userManager)
    {
        const string email = "admin@kafeeli.com";
        const string password = "Admin@123456";

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FirstName = "System",
                FatherName = "Super",
                GrandfatherName = "Admin",
                FamilyName = "User",
                FullName = "System Super Admin",
                UserName = email,
                Email = email,
                PhoneNumber = "+970000000000",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // UserManager creates Identity users and hashes passwords internally.
            // This hardcoded password is for local development only.
            var createUserResult = await userManager.CreateAsync(user, password);

            if (!createUserResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create SuperAdmin user: {FormatIdentityErrors(createUserResult)}");
            }
        }

        var isInRole = await userManager.IsInRoleAsync(user, "SuperAdmin");

        if (!isInRole)
        {
            var addToRoleResult = await userManager.AddToRoleAsync(user, "SuperAdmin");

            if (!addToRoleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to assign SuperAdmin role: {FormatIdentityErrors(addToRoleResult)}");
            }
        }

        return user;
    }

    private static async Task EnsureSuperAdminProfileExistsAsync(
        AppDbContext context,
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        var adminProfileExists = await context.Admins
            .AnyAsync(admin => admin.UserId == user.Id, cancellationToken);

        if (adminProfileExists)
        {
            return;
        }

        context.Admins.Add(new Admin
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            AdminLevel = AdminLevel.SuperAdmin,
            Department = "System",
            JobTitle = "Super Admin",
            CanApproveGuardians = true,
            CanApproveOrphans = true,
            CanApprovePayments = true,
            CanManageAdmins = true,
            IsActive = true,
            CreatedByAdminId = null,
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync(cancellationToken);
    }

    private static string FormatIdentityErrors(IdentityResult result)
    {
        return string.Join("; ", result.Errors.Select(error => error.Description));
    }
}
