using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Guardians;

public class GuardianGetterService : IGuardianGetterService
{
    private readonly AppDbContext _context;

    public GuardianGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GuardianProfileResponse>> GetCurrentGuardianProfileAsync(Guid userId)
    {
        // Getter service only reads data. It does not change guardian or user records.
        // Guardian is linked to ApplicationUser by UserId.
        // userId comes from the validated JWT token, so the caller cannot choose another profile.
        var guardian = await _context.Guardians
            .Include(guardian => guardian.User)
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<GuardianProfileResponse>.Failure("Guardian profile was not found.");
        }

        return Result<GuardianProfileResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian profile loaded successfully.");
    }

    private static GuardianProfileResponse MapToResponse(Guardian guardian)
    {
        // Return a DTO instead of the EF entity so database relationships stay hidden from API clients.
        return new GuardianProfileResponse
        {
            GuardianId = guardian.Id,
            UserId = guardian.UserId,
            FullName = guardian.User.FullName,
            Email = guardian.User.Email ?? string.Empty,
            PhoneNumber = guardian.User.PhoneNumber ?? string.Empty,
            DateOfBirth = guardian.DateOfBirth,
            Gender = guardian.Gender,
            City = guardian.City,
            Country = guardian.Country,
            Address = guardian.Address,
            Occupation = guardian.Occupation,
            MonthlyIncome = guardian.MonthlyIncome,
            VerificationStatus = guardian.VerificationStatus,
            RejectionReason = guardian.RejectionReason,
            ApprovedAt = guardian.ApprovedAt,
            CreatedAt = guardian.CreatedAt,
            UpdatedAt = guardian.UpdatedAt
        };
    }
}
