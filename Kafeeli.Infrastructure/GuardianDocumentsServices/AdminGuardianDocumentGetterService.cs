using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.GuardianDocuments;

public class AdminGuardianDocumentGetterService : IAdminGuardianDocumentGetterService
{
    private readonly AppDbContext _context;

    public AdminGuardianDocumentGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<AdminGuardianDocumentResponse>>> GetPendingGuardianDocumentsAsync()
    {
        // Each document has its own review status. This query lists only documents waiting for review.
        var documents = await _context.GuardianDocuments
            .Include(document => document.Guardian)
            .ThenInclude(guardian => guardian.User)
            .Where(document => document.VerificationStatus == DocumentVerificationStatus.Pending)
            .OrderBy(document => document.CreatedAt)
            .ToListAsync();

        var response = documents
            .Select(MapToResponse)
            .ToList();

        return Result<List<AdminGuardianDocumentResponse>>.SuccessResult(
            response,
            "Pending guardian documents loaded successfully.");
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
