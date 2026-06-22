using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;
using Kafeeli.Core.ServiceContracts.Families;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Families;

public class FamilyCreatorService : IFamilyCreatorService
{
    private readonly AppDbContext _context;

    public FamilyCreatorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<FamilyResponse>> CreateFamilyAsync(Guid userId, CreateFamilyRequest request)
    {
        // Guardian is found using JWT userId. The frontend does not send GuardianId.
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<FamilyResponse>.Failure("Guardian profile was not found.");
        }

        // Only approved guardians can create families.
        if (guardian.VerificationStatus != VerificationStatus.Approved)
        {
            return Result<FamilyResponse>.Failure("Your guardian verification must be approved before adding families.");
        }

        var validationErrors = ValidateRequest(
            request.FamilyName,
            request.City,
            request.Address,
            request.FamilyMembersCount,
            request.MonthlyNeedAmount);

        if (validationErrors.Count > 0)
        {
            return Result<FamilyResponse>.Failure(validationErrors, "Family create request is invalid.");
        }

        var now = DateTime.UtcNow;
        var family = new Family
        {
            Id = Guid.NewGuid(),
            GuardianId = guardian.Id,
            FamilyName = request.FamilyName,
            City = request.City,
            Address = request.Address,
            CaseDescription = request.Description ?? string.Empty,
            MonthlyNeedAmount = request.MonthlyNeedAmount,
            Status = FamilyStatus.PendingReview,
            CreatedAt = now,
            UpdatedAt = null
        };

        // New families start pending admin review. Admin approval will be implemented later.
        _context.Families.Add(family);
        await _context.SaveChangesAsync();

        return Result<FamilyResponse>.SuccessResult(
            MapToResponse(family),
            "Family created successfully.");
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
        // FamilyMembersCount and RejectionReason are not stored on the current Family entity yet.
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
