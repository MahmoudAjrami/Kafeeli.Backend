using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Users;
using Kafeeli.Core.ServiceContracts.Users;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Users;

public class CurrentUserGetterService : ICurrentUserGetterService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CurrentUserGetterService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<Result<CurrentUserProfileResponse>> GetCurrentUserProfileAsync(Guid userId)
    {
        // This service follows the Single Responsibility Principle: it only reads the current user profile.
        // The userId comes from the validated JWT token in the controller.
        // Include loads profile rows; roles now come from ASP.NET Core Identity.
        var user = await _context.Users
            .Include(user => user.Sponsor)
            .Include(user => user.Guardian)
            .Include(user => user.Admin)
            .FirstOrDefaultAsync(user => user.Id == userId);

        if (user is null)
        {
            return Result<CurrentUserProfileResponse>.Failure("User profile was not found.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        // The API returns a DTO instead of the Identity entity so only safe, client-focused fields are exposed.
        var response = new CurrentUserProfileResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            IsEmailVerified = user.EmailConfirmed,
            IsActive = user.IsActive,
            Roles = roles.ToList(),
            HasSponsorProfile = user.Sponsor != null,
            HasGuardianProfile = user.Guardian != null,
            HasAdminProfile = user.Admin != null
        };

        return Result<CurrentUserProfileResponse>.SuccessResult(response, "Current user profile loaded successfully.");
    }
}
