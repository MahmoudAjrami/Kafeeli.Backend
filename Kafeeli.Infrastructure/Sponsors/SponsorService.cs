using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Sponsors;
using Kafeeli.Application.Interfaces.Sponsors;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Sponsors;

public class SponsorService : ISponsorService
{
    private readonly AppDbContext _context;

    public SponsorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<SponsorProfileResponse>> GetCurrentSponsorProfileAsync(Guid userId)
    {
        // Sponsor is linked to User by UserId. We include User because sponsor profile responses
        // combine sponsor-specific fields with login identity fields such as name, email, and phone.
        var sponsor = await LoadSponsorByUserIdAsync(userId);

        if (sponsor is null)
        {
            return Result<SponsorProfileResponse>.Failure("Sponsor profile was not found.");
        }

        return Result<SponsorProfileResponse>.SuccessResult(
            MapToResponse(sponsor),
            "Sponsor profile loaded successfully.");
    }

    public async Task<Result<SponsorProfileResponse>> UpdateCurrentSponsorProfileAsync(
        Guid userId,
        UpdateSponsorProfileRequest request)
    {
        // This update is intentionally limited to Sponsor-specific profile fields. User login data
        // such as full name, email, phone number, and password belongs to the User record.
        var sponsor = await LoadSponsorByUserIdAsync(userId);

        if (sponsor is null)
        {
            return Result<SponsorProfileResponse>.Failure("Sponsor profile was not found.");
        }

        sponsor.Country = request.Country ?? string.Empty;
        sponsor.ProfileImagePath = request.ProfileImagePath;
        sponsor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Result<SponsorProfileResponse>.SuccessResult(
            MapToResponse(sponsor),
            "Sponsor profile updated successfully.");
    }

    private Task<Sponsor?> LoadSponsorByUserIdAsync(Guid userId)
    {
        return _context.Sponsors
            .Include(sponsor => sponsor.User)
            .FirstOrDefaultAsync(sponsor => sponsor.UserId == userId);
    }

    private static SponsorProfileResponse MapToResponse(Sponsor sponsor)
    {
        return new SponsorProfileResponse
        {
            SponsorId = sponsor.Id,
            UserId = sponsor.UserId,
            FullName = sponsor.User.FullName,
            Email = sponsor.User.Email,
            PhoneNumber = sponsor.User.PhoneNumber,
            Country = string.IsNullOrWhiteSpace(sponsor.Country) ? null : sponsor.Country,
            ProfileImagePath = sponsor.ProfileImagePath,
            CreatedAt = sponsor.CreatedAt,
            UpdatedAt = sponsor.UpdatedAt
        };
    }
}
