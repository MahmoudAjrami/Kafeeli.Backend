using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;
using Kafeeli.Core.ServiceContracts.Families;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Families;

public class FamilyGetterService : IFamilyGetterService
{
    private readonly AppDbContext _context;

    public FamilyGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<FamilyResponse>>> GetCurrentGuardianFamiliesAsync(Guid userId)
    {
        // Guardian can only access their own families. The Guardian is found using JWT userId.
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<List<FamilyResponse>>.Failure("Guardian profile was not found.");
        }

        var families = await _context.Families
            .Where(family => family.GuardianId == guardian.Id)
            .OrderByDescending(family => family.CreatedAt)
            .ToListAsync();

        var response = families
            .Select(MapToResponse)
            .ToList();

        return Result<List<FamilyResponse>>.SuccessResult(response, "Families loaded successfully.");
    }

    public async Task<Result<FamilyResponse>> GetCurrentGuardianFamilyByIdAsync(Guid userId, Guid familyId)
    {
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<FamilyResponse>.Failure("Guardian profile was not found.");
        }

        // The family id is accepted only if it belongs to the current guardian.
        var family = await _context.Families
            .FirstOrDefaultAsync(family => family.Id == familyId && family.GuardianId == guardian.Id);

        if (family is null)
        {
            return Result<FamilyResponse>.Failure("Family was not found.");
        }

        return Result<FamilyResponse>.SuccessResult(
            MapToResponse(family),
            "Family loaded successfully.");
    }

    private static FamilyResponse MapToResponse(Family family)
    {
        return new FamilyResponse
        {
            FamilyId = family.Id,
            GuardianId = family.GuardianId,
            FamilyName = family.FamilyName,
            City = family.City,
            Address = family.Address,
            FamilyMembersCount = 0,
            MonthlyNeedAmount = family.MonthlyNeedAmount ?? 0,
            Description = family.CaseDescription,
            Status = family.Status,
            RejectionReason = null,
            CreatedAt = family.CreatedAt,
            UpdatedAt = family.UpdatedAt
        };
    }
}
