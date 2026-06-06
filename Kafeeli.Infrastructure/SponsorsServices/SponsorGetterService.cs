using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Sponsors;
using Kafeeli.Core.ServiceContracts.Sponsors;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Sponsors;

public class SponsorGetterService : ISponsorGetterService
{
    private readonly AppDbContext _context;

    public SponsorGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<SponsorProfileResponse>> GetCurrentSponsorProfileAsync(Guid userId)
    {
        // This service follows the Single Responsibility Principle: it only reads sponsor profile data.
        // Sponsor is linked to User by UserId, which comes from the validated JWT in the controller.
        var sponsor = await _context.Sponsors
            .Include(sponsor => sponsor.User)
            .FirstOrDefaultAsync(sponsor => sponsor.UserId == userId);

        if (sponsor is null)
        {
            return Result<SponsorProfileResponse>.Failure("Sponsor profile was not found.");
        }

        return Result<SponsorProfileResponse>.SuccessResult(
            MapToResponse(sponsor),
            "Sponsor profile loaded successfully.");
    }

    private static SponsorProfileResponse MapToResponse(Sponsor sponsor)
    {
        // Return a DTO instead of the EF entity so API clients only receive fields meant for them.
        return new SponsorProfileResponse
        {
            SponsorId = sponsor.Id,
            UserId = sponsor.UserId,
            FullName = sponsor.User.FullName,
            Email = sponsor.User.Email ?? string.Empty,
            PhoneNumber = sponsor.User.PhoneNumber ?? string.Empty,
            Country = string.IsNullOrWhiteSpace(sponsor.Country) ? null : sponsor.Country,
            ProfileImagePath = sponsor.ProfileImagePath,
            CreatedAt = sponsor.CreatedAt,
            UpdatedAt = sponsor.UpdatedAt
        };
    }
}
