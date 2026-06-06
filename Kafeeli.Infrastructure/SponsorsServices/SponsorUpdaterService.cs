using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Sponsors;
using Kafeeli.Core.ServiceContracts.Sponsors;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Sponsors;

public class SponsorUpdaterService : ISponsorUpdaterService
{
    private readonly AppDbContext _context;

    public SponsorUpdaterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<SponsorProfileResponse>> UpdateCurrentSponsorProfileAsync(
        Guid userId,
        UpdateSponsorProfileRequest request)
    {
        // This service follows the Single Responsibility Principle: it only updates sponsor profile data.
        // Sponsor is linked to User by UserId, so users cannot choose another sponsor profile to update.
        var sponsor = await _context.Sponsors
            .Include(sponsor => sponsor.User)
            .FirstOrDefaultAsync(sponsor => sponsor.UserId == userId);

        if (sponsor is null)
        {
            return Result<SponsorProfileResponse>.Failure("Sponsor profile was not found.");
        }

        // Only Sponsor-specific fields are updated here. User login fields stay unchanged.
        sponsor.Country = request.Country ?? string.Empty;
        sponsor.ProfileImagePath = request.ProfileImagePath;
        sponsor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Result<SponsorProfileResponse>.SuccessResult(
            MapToResponse(sponsor),
            "Sponsor profile updated successfully.");
    }

    private static SponsorProfileResponse MapToResponse(Sponsor sponsor)
    {
        // Return a DTO instead of the EF entity so navigation properties and database details stay hidden.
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
