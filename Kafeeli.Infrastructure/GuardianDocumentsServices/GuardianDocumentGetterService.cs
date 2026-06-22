using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Kafeeli.Domain.Entities;
using Kafeeli.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.GuardianDocuments;

public class GuardianDocumentGetterService : IGuardianDocumentGetterService
{
    private readonly AppDbContext _context;

    public GuardianDocumentGetterService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<GuardianDocumentResponse>>> GetCurrentGuardianDocumentsAsync(Guid userId)
    {
        // Guardian is found using the JWT userId, not a guardian id from the frontend.
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<List<GuardianDocumentResponse>>.Failure("Guardian profile was not found.");
        }

        // This getter service only reads documents for the current guardian.
        var documents = await _context.GuardianDocuments
            .Where(document => document.GuardianId == guardian.Id)
            .OrderByDescending(document => document.CreatedAt)
            .Select(document => MapToResponse(document))
            .ToListAsync();

        return Result<List<GuardianDocumentResponse>>.SuccessResult(
            documents,
            "Guardian documents loaded successfully.");
    }

    private static GuardianDocumentResponse MapToResponse(GuardianDocument document)
    {
        return new GuardianDocumentResponse
        {
            DocumentId = document.Id,
            GuardianId = document.GuardianId,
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
