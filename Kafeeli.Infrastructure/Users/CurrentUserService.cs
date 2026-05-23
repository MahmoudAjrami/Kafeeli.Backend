using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Users;
using Kafeeli.Application.Interfaces.Users;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Users;

public class CurrentUserService : ICurrentUserService
{
    private readonly AppDbContext _context;

    public CurrentUserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CurrentUserProfileResponse>> GetCurrentUserProfileAsync(Guid userId)
    {
        // The JWT tells us who is calling, but the database is the source of truth for mutable
        // profile data such as phone number, active status, verification status, roles, and profiles.
        var user = await _context.Users
            .Include(user => user.UserRoles)
            .Include(user => user.Sponsor)
            .Include(user => user.Guardian)
            .Include(user => user.Admin)
            .FirstOrDefaultAsync(user => user.Id == userId);

        if (user is null)
        {
            return Result<CurrentUserProfileResponse>.Failure("User profile was not found.");
        }

        var response = new CurrentUserProfileResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            IsEmailVerified = user.IsEmailVerified,
            IsActive = user.IsActive,
            Roles = user.UserRoles
                .Select(userRole => userRole.Role.ToString())
                .ToList(),
            HasSponsorProfile = user.Sponsor != null,
            HasGuardianProfile = user.Guardian != null,
            HasAdminProfile = user.Admin != null
        };

        return Result<CurrentUserProfileResponse>.SuccessResult(response, "Current user profile loaded successfully.");
    }
}
