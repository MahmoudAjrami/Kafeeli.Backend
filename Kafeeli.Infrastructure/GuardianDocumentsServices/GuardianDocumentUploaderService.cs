using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Kafeeli.Domain.Entities;
using Kafeeli.Domain.Enums;
using Kafeeli.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Kafeeli.Infrastructure.GuardianDocuments;

public class GuardianDocumentUploaderService : IGuardianDocumentUploaderService
{
    private const long MaximumFileSizeBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".pdf"
    };

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public GuardianDocumentUploaderService(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<Result<GuardianDocumentResponse>> UploadCurrentGuardianDocumentAsync(
        Guid userId,
        GuardianDocumentType documentType,
        Stream fileStream,
        string originalFileName,
        string contentType,
        long fileSize)
    {
        // Guardian is found using the JWT userId. The frontend does not send GuardianId.
        var guardian = await _context.Guardians
            .FirstOrDefaultAsync(guardian => guardian.UserId == userId);

        if (guardian is null)
        {
            return Result<GuardianDocumentResponse>.Failure("Guardian profile was not found.");
        }

        // File type and size are validated for security before writing anything to disk.
        var validationErrors = ValidateUpload(documentType, originalFileName, fileSize);

        if (validationErrors.Count > 0)
        {
            return Result<GuardianDocumentResponse>.Failure(
                validationErrors,
                "Guardian document upload request is invalid.");
        }

        var safeOriginalFileName = Path.GetFileName(originalFileName);
        var extension = Path.GetExtension(safeOriginalFileName);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var relativeFolderPath = Path.Combine("storage", "guardian-documents", guardian.Id.ToString());
        var physicalFolderPath = Path.Combine(_environment.ContentRootPath, relativeFolderPath);

        // This folder is outside wwwroot, so files are not publicly served by ASP.NET Core static files.
        // A dedicated FileStorageService should replace this simple local storage in production.
        Directory.CreateDirectory(physicalFolderPath);

        var physicalFilePath = Path.Combine(physicalFolderPath, storedFileName);

        await using (var destinationStream = File.Create(physicalFilePath))
        {
            await fileStream.CopyToAsync(destinationStream);
        }

        var now = DateTime.UtcNow;
        var document = new GuardianDocument
        {
            Id = Guid.NewGuid(),
            GuardianId = guardian.Id,
            DocumentType = documentType,
            OriginalFileName = safeOriginalFileName,
            StoredFileName = storedFileName,
            FilePath = Path.Combine(relativeFolderPath, storedFileName).Replace('\\', '/'),
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            FileSizeBytes = fileSize,
            VerificationStatus = DocumentVerificationStatus.Pending,
            RejectionReason = null,
            UploadedAt = now,
            ReviewedAt = null,
            ReviewedByAdminId = null,
            CreatedAt = now,
            UpdatedAt = null
        };

        // Files are uploaded separately from registration. Every new upload starts as Pending.
        // Admin approval/rejection will be implemented later, so old documents are not deleted here.
        _context.GuardianDocuments.Add(document);
        await _context.SaveChangesAsync();

        return Result<GuardianDocumentResponse>.SuccessResult(
            MapToResponse(document),
            "Guardian document uploaded successfully.");
    }

    private static List<string> ValidateUpload(
        GuardianDocumentType documentType,
        string originalFileName,
        long fileSize)
    {
        var errors = new List<string>();

        if (!Enum.IsDefined(typeof(GuardianDocumentType), documentType))
        {
            errors.Add("Document type is required.");
        }

        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            errors.Add("File is required.");
        }

        if (fileSize <= 0)
        {
            errors.Add("File size must be greater than 0.");
        }

        if (fileSize > MaximumFileSizeBytes)
        {
            errors.Add("File size must not exceed 5 MB.");
        }

        var extension = Path.GetExtension(originalFileName);

        if (string.IsNullOrWhiteSpace(extension))
        {
            errors.Add("File extension is required.");
        }
        else if (!AllowedExtensions.Contains(extension))
        {
            errors.Add("Allowed file extensions are .jpg, .jpeg, .png, and .pdf.");
        }

        return errors;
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
