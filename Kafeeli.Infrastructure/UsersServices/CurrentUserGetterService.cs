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
        var user = await _context.Users
            .FirstOrDefaultAsync(user => user.Id == userId);

        if (user is null)
        {
            return Result<CurrentUserProfileResponse>.Failure("لم يتم العثور على المستخدم.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var response = new CurrentUserProfileResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Roles = roles.ToList()
        };

        return Result<CurrentUserProfileResponse>.SuccessResult(
            response,
            "تم جلب بيانات المستخدم بنجاح.");
    }
}
