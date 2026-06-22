using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Guardians;

public class AdminGuardianVerificationReviewService : IAdminGuardianVerificationReviewService
{
    private static readonly GuardianDocumentType[] RequiredDocumentTypes =
    {
        GuardianDocumentType.NationalIdFront,
        GuardianDocumentType.NationalIdBack,
        GuardianDocumentType.GuardianshipProof,
        GuardianDocumentType.SelfieVideoWithId
    };

    private readonly AppDbContext _context;

    public AdminGuardianVerificationReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GuardianVerificationStatusResponse>> ApproveGuardianVerificationAsync(
        Guid adminUserId,
        Guid guardianId)
    {
        // The backend gets adminUserId from JWT claims. The frontend sends guardianId because admins review other users.
        var admin = await _context.Admins
            .FirstOrDefaultAsync(admin => admin.UserId == adminUserId);

        if (admin is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Admin profile was not found.");
        }

        var guardian = await GetGuardianWithDocumentsAsync(guardianId);

        if (guardian is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Guardian profile was not found.");
        }

        var requiredDocuments = BuildRequiredDocumentStatuses(guardian.GuardianDocuments);
        var approvalError = ValidateReadyForApproval(requiredDocuments);

        if (!string.IsNullOrWhiteSpace(approvalError))
        {
            return Result<GuardianVerificationStatusResponse>.Failure(approvalError);
        }

        var now = DateTime.UtcNow;

        // Overall approval requires all required documents to be approved.
        guardian.VerificationStatus = VerificationStatus.Approved;
        guardian.RejectionReason = null;
        guardian.ApprovedAt = now;
        guardian.ApprovedByAdminId = admin.Id;
        guardian.UpdatedAt = now;

        await _context.SaveChangesAsync();

        return Result<GuardianVerificationStatusResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian verification approved successfully.");
    }

    public async Task<Result<GuardianVerificationStatusResponse>> RejectGuardianVerificationAsync(
        Guid adminUserId,
        Guid guardianId,
        string rejectionReason)
    {
        var admin = await _context.Admins
            .FirstOrDefaultAsync(admin => admin.UserId == adminUserId);

        if (admin is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Admin profile was not found.");
        }

        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Rejection reason is required.");
        }

        if (rejectionReason.Length > 500)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Rejection reason must not exceed 500 characters.");
        }

        var guardian = await GetGuardianWithDocumentsAsync(guardianId);

        if (guardian is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Guardian profile was not found.");
        }

        var now = DateTime.UtcNow;

        guardian.VerificationStatus = VerificationStatus.Rejected;
        guardian.RejectionReason = rejectionReason;
        guardian.ApprovedAt = null;
        guardian.ApprovedByAdminId = null;
        guardian.UpdatedAt = now;

        await _context.SaveChangesAsync();

        return Result<GuardianVerificationStatusResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian verification rejected successfully.");
    }

    public async Task<Result<GuardianVerificationStatusResponse>> RecalculateGuardianVerificationStatusAsync(Guid guardianId)
    {
        var guardian = await GetGuardianWithDocumentsAsync(guardianId);

        if (guardian is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Guardian profile was not found.");
        }

        var requiredDocuments = BuildRequiredDocumentStatuses(guardian.GuardianDocuments);

        if (requiredDocuments.All(document => document.IsApproved))
        {
            guardian.VerificationStatus = VerificationStatus.Approved;
            guardian.RejectionReason = null;
        }
        else if (requiredDocuments.Any(document => document.LatestDocumentStatus == DocumentVerificationStatus.Rejected))
        {
            guardian.VerificationStatus = VerificationStatus.NeedsUpdate;
        }
        else
        {
            guardian.VerificationStatus = VerificationStatus.Pending;
        }

        // Recalculate updates the status from document state only. It does not set ApprovedByAdminId.
        guardian.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Result<GuardianVerificationStatusResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian verification status recalculated successfully.");
    }

    private async Task<Guardian?> GetGuardianWithDocumentsAsync(Guid guardianId)
    {
        return await _context.Guardians
            .Include(guardian => guardian.User)
            .Include(guardian => guardian.GuardianDocuments)
            .FirstOrDefaultAsync(guardian => guardian.Id == guardianId);
    }

    private static string ValidateReadyForApproval(List<RequiredGuardianDocumentStatusItem> requiredDocuments)
    {
        foreach (var document in requiredDocuments)
        {
            if (!document.IsUploaded)
            {
                return $"Required document {document.DocumentType} is missing.";
            }

            if (!document.IsApproved)
            {
                return $"Required document {document.DocumentType} is not approved.";
            }
        }

        return string.Empty;
    }

    private static GuardianVerificationStatusResponse MapToResponse(Guardian guardian)
    {
        var requiredDocuments = BuildRequiredDocumentStatuses(guardian.GuardianDocuments);

        return new GuardianVerificationStatusResponse
        {
            GuardianId = guardian.Id,
            UserId = guardian.UserId,
            FullName = guardian.User.FullName,
            Email = guardian.User.Email ?? string.Empty,
            VerificationStatus = guardian.VerificationStatus,
            RequiredDocuments = requiredDocuments,
            IsReadyForApproval = requiredDocuments.All(document => document.IsApproved),
            ApprovedAt = guardian.ApprovedAt,
            ApprovedByAdminId = guardian.ApprovedByAdminId,
            RejectionReason = guardian.RejectionReason
        };
    }

    private static List<RequiredGuardianDocumentStatusItem> BuildRequiredDocumentStatuses(
        IEnumerable<GuardianDocument> documents)
    {
        var response = new List<RequiredGuardianDocumentStatusItem>();

        foreach (var documentType in RequiredDocumentTypes)
        {
            // Latest upload per document type is used because guardians can re-upload rejected documents.
            var latestDocument = documents
                .Where(document => document.DocumentType == documentType)
                .OrderByDescending(document => document.CreatedAt)
                .FirstOrDefault();

            if (latestDocument is null)
            {
                response.Add(new RequiredGuardianDocumentStatusItem
                {
                    DocumentType = documentType,
                    IsUploaded = false,
                    IsApproved = false
                });

                continue;
            }

            response.Add(new RequiredGuardianDocumentStatusItem
            {
                DocumentType = documentType,
                IsUploaded = true,
                IsApproved = latestDocument.VerificationStatus == DocumentVerificationStatus.Approved,
                LatestDocumentStatus = latestDocument.VerificationStatus,
                LatestDocumentId = latestDocument.Id,
                LatestUploadedAt = latestDocument.CreatedAt,
                RejectionReason = latestDocument.RejectionReason
            });
        }

        return response;
    }
}
