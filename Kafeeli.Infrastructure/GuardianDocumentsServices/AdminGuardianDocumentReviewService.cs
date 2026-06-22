using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.GuardianDocuments;

public class AdminGuardianDocumentReviewService : IAdminGuardianDocumentReviewService
{
    private readonly AppDbContext _context;

    public AdminGuardianDocumentReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<AdminGuardianDocumentResponse>> ApproveGuardianDocumentAsync(
        Guid adminUserId,
        Guid documentId)
    {
        // Admin user id comes from JWT claims. The frontend does not send the admin id.
        var admin = await _context.Admins
            .FirstOrDefaultAsync(admin => admin.UserId == adminUserId);

        if (admin is null)
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Admin profile was not found.");
        }

        var document = await GetDocumentWithGuardianAsync(documentId);

        if (document is null)
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Guardian document was not found.");
        }

        var reviewError = ValidateDocumentCanBeReviewed(document);

        if (!string.IsNullOrWhiteSpace(reviewError))
        {
            return Result<AdminGuardianDocumentResponse>.Failure(reviewError);
        }

        var now = DateTime.UtcNow;

        document.VerificationStatus = DocumentVerificationStatus.Approved;
        document.RejectionReason = null;
        document.ReviewedAt = now;
        document.ReviewedByAdminId = admin.Id;
        document.UpdatedAt = now;

        // Guardian overall verification is separate from individual document review.
        // This phase reviews only the document record.
        await _context.SaveChangesAsync();

        return Result<AdminGuardianDocumentResponse>.SuccessResult(
            MapToResponse(document),
            "Guardian document approved successfully.");
    }

    public async Task<Result<AdminGuardianDocumentResponse>> RejectGuardianDocumentAsync(
        Guid adminUserId,
        Guid documentId,
        string rejectionReason)
    {
        // Admin profile is needed because ReviewedByAdminId references Admin, not ApplicationUser.
        var admin = await _context.Admins
            .FirstOrDefaultAsync(admin => admin.UserId == adminUserId);

        if (admin is null)
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Admin profile was not found.");
        }

        if (string.IsNullOrWhiteSpace(rejectionReason))
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Rejection reason is required.");
        }

        if (rejectionReason.Length > 500)
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Rejection reason must not exceed 500 characters.");
        }

        var document = await GetDocumentWithGuardianAsync(documentId);

        if (document is null)
        {
            return Result<AdminGuardianDocumentResponse>.Failure("Guardian document was not found.");
        }

        var reviewError = ValidateDocumentCanBeReviewed(document);

        if (!string.IsNullOrWhiteSpace(reviewError))
        {
            return Result<AdminGuardianDocumentResponse>.Failure(reviewError);
        }

        var now = DateTime.UtcNow;

        document.VerificationStatus = DocumentVerificationStatus.Rejected;
        document.RejectionReason = rejectionReason;
        document.ReviewedAt = now;
        document.ReviewedByAdminId = admin.Id;
        document.UpdatedAt = now;

        // Admin approval/rejection for the Guardian profile itself will be implemented later.
        await _context.SaveChangesAsync();

        return Result<AdminGuardianDocumentResponse>.SuccessResult(
            MapToResponse(document),
            "Guardian document rejected successfully.");
    }

    private async Task<GuardianDocument?> GetDocumentWithGuardianAsync(Guid documentId)
    {
        return await _context.GuardianDocuments
            .Include(document => document.Guardian)
            .ThenInclude(guardian => guardian.User)
            .FirstOrDefaultAsync(document => document.Id == documentId);
    }

    private static string ValidateDocumentCanBeReviewed(GuardianDocument document)
    {
        if (document.VerificationStatus == DocumentVerificationStatus.Approved)
        {
            return "Guardian document is already approved.";
        }

        if (document.VerificationStatus == DocumentVerificationStatus.Rejected)
        {
            return "Guardian document is already rejected.";
        }

        if (document.VerificationStatus != DocumentVerificationStatus.Pending)
        {
            return "Only pending guardian documents can be reviewed.";
        }

        return string.Empty;
    }

    private static AdminGuardianDocumentResponse MapToResponse(GuardianDocument document)
    {
        return new AdminGuardianDocumentResponse
        {
            DocumentId = document.Id,
            GuardianId = document.GuardianId,
            GuardianUserId = document.Guardian.UserId,
            GuardianFullName = document.Guardian.User.FullName,
            GuardianEmail = document.Guardian.User.Email ?? string.Empty,
            DocumentType = document.DocumentType,
            FileName = document.OriginalFileName,
            FilePath = document.FilePath,
            ContentType = document.ContentType,
            FileSize = document.FileSizeBytes,
            VerificationStatus = document.VerificationStatus,
            RejectionReason = document.RejectionReason,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt,
            ReviewedAt = document.ReviewedAt,
            ReviewedByAdminId = document.ReviewedByAdminId
        };
    }
}
