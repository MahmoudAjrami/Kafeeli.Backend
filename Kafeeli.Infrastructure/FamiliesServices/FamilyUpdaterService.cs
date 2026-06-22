using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;
using Kafeeli.Core.ServiceContracts.Families;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Families;

public class FamilyUpdaterService : IFamilyUpdaterService
{
    private readonly AppDbContext _context;

    public FamilyUpdaterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<FamilyResponse>> UpdateCurrentGuardianFamilyAsync(
        Guid userId,
        Guid familyId,
        UpdateFamilyRequest request)
    {
        // Guardian can update only families under their own account.
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<FamilyResponse>.Failure("Guardian profile was not found.");
        }

        var family = await _context.Families
            .FirstOrDefaultAsync(family => family.Id == familyId && family.GuardianId == guardian.Id);

        if (family is null)
        {
            return Result<FamilyResponse>.Failure("Family was not found.");
        }

        if (!CanGuardianUpdateFamily(family.Status))
        {
            return Result<FamilyResponse>.Failure("Family cannot be updated in its current status.");
        }

        var validationErrors = ValidateRequest(
            request.FamilyName,
            request.City,
            request.Address,
            request.FamilyMembersCount,
            request.MonthlyNeedAmount);

        if (validationErrors.Count > 0)
        {
            return Result<FamilyResponse>.Failure(validationErrors, "Family update request is invalid.");
        }

        family.FamilyName = request.FamilyName;
        family.City = request.City;
        family.Address = request.Address;
        family.CaseDescription = request.Description ?? string.Empty;
        family.MonthlyNeedAmount = request.MonthlyNeedAmount;
        family.UpdatedAt = DateTime.UtcNow;

        if (family.Status == FamilyStatus.Rejected)
        {
            family.Status = FamilyStatus.PendingReview;
        }

        await _context.SaveChangesAsync();

        return Result<FamilyResponse>.SuccessResult(
            MapToResponse(family),
            "Family updated successfully.");
    }

    private static bool CanGuardianUpdateFamily(FamilyStatus status)
    {
        if (status == FamilyStatus.PendingReview)
        {
            return true;
        }

        if (status == FamilyStatus.Rejected)
        {
            return true;
        }

        return false;
    }

    private static List<string> ValidateRequest(
        string familyName,
        string city,
        string address,
        int familyMembersCount,
        decimal monthlyNeedAmount)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(familyName))
        {
            errors.Add("Family name is required.");
        }

        if (familyName.Length > 150)
        {
            errors.Add("Family name must not exceed 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            errors.Add("City is required.");
        }

        if (city.Length > 100)
        {
            errors.Add("City must not exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            errors.Add("Address is required.");
        }

        if (address.Length > 300)
        {
            errors.Add("Address must not exceed 300 characters.");
        }

        if (familyMembersCount <= 0)
        {
            errors.Add("Family members count must be greater than 0.");
        }

        if (monthlyNeedAmount <= 0)
        {
            errors.Add("Monthly need amount must be greater than 0.");
        }

        return errors;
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
