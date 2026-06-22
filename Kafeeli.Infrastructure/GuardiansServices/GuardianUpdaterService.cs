using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Guardians;

public class GuardianUpdaterService : IGuardianUpdaterService
{
    private readonly AppDbContext _context;

    public GuardianUpdaterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GuardianProfileResponse>> UpdateCurrentGuardianProfileAsync(
        Guid userId,
        UpdateGuardianProfileRequest request)
    {
        // Updater service only updates profile fields. It does not update login or role data.
        // Guardian is linked to ApplicationUser by UserId.
        // userId comes from the validated JWT token, so users cannot edit another guardian profile.
        var guardian = await _context.Guardians
            .Include(guardian => guardian.User)
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<GuardianProfileResponse>.Failure("Guardian profile was not found.");
        }

        var validationErrors = ValidateRequest(request);

        if (validationErrors.Count > 0)
        {
            return Result<GuardianProfileResponse>.Failure(
                validationErrors,
                "Guardian profile update request is invalid.");
        }

        // Only guardian profile fields are updated here. ApplicationUser login data stays unchanged.
        guardian.DateOfBirth = request.DateOfBirth;
        guardian.Gender = request.Gender;
        guardian.City = request.City;
        guardian.Country = request.Country;
        guardian.Address = request.Address;
        guardian.Occupation = request.Occupation;
        guardian.MonthlyIncome = request.MonthlyIncome;
        guardian.UpdatedAt = DateTime.UtcNow;

        // VerificationStatus is controlled by admin/document review, not by the guardian.
        await _context.SaveChangesAsync();

        return Result<GuardianProfileResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian profile updated successfully.");
    }

    private static List<string> ValidateRequest(UpdateGuardianProfileRequest request)
    {
        var errors = new List<string>();

        if (request.DateOfBirth == default)
        {
            errors.Add("Date of birth is required.");
        }

        if (!Enum.IsDefined(typeof(Gender), request.Gender))
        {
            errors.Add("Gender is required.");
        }

        if (string.IsNullOrWhiteSpace(request.City))
        {
            errors.Add("City is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Country))
        {
            errors.Add("Country is required.");
        }

        return errors;
    }

    private static GuardianProfileResponse MapToResponse(Guardian guardian)
    {
        // Return a DTO so API clients do not receive navigation properties or fields they cannot edit.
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
