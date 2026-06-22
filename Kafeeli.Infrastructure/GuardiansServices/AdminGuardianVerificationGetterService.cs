using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.Guardians;

public class AdminGuardianVerificationGetterService : IAdminGuardianVerificationGetterService
{
    private static readonly GuardianDocumentType[] RequiredDocumentTypes =
    {
        GuardianDocumentType.NationalIdFront,
        GuardianDocumentType.NationalIdBack,
        GuardianDocumentType.GuardianshipProof,
        GuardianDocumentType.SelfieVideoWithId
    };

    private readonly AppDbContext _context;

    public AdminGuardianVerificationGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GuardianVerificationStatusResponse>> GetGuardianVerificationStatusAsync(Guid guardianId)
    {
        // Guardian.VerificationStatus is the overall verification status.
        // Individual documents have their own statuses and are inspected here for admin review.
        var guardian = await _context.Guardians
            .Include(guardian => guardian.User)
            .Include(guardian => guardian.GuardianDocuments)
            .FirstOrDefaultAsync(guardian => guardian.Id == guardianId);

        if (guardian is null)
        {
            return Result<GuardianVerificationStatusResponse>.Failure("Guardian profile was not found.");
        }

        return Result<GuardianVerificationStatusResponse>.SuccessResult(
            MapToResponse(guardian),
            "Guardian verification status loaded successfully.");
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
