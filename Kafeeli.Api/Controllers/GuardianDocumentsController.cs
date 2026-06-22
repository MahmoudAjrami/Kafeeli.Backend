using System.Security.Claims;
using Kafeeli.Api.Requests.GuardianDocuments;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/guardians/me/documents")]
[Authorize(Roles = "Guardian,SuperAdmin")]
public class GuardianDocumentsController : ControllerBase
{
    private readonly IGuardianDocumentGetterService _guardianDocumentGetterService;
    private readonly IGuardianDocumentUploaderService _guardianDocumentUploaderService;

    public GuardianDocumentsController(
        IGuardianDocumentGetterService guardianDocumentGetterService,
        IGuardianDocumentUploaderService guardianDocumentUploaderService)
    {
        _guardianDocumentGetterService = guardianDocumentGetterService;
        _guardianDocumentUploaderService = guardianDocumentUploaderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Result<List<GuardianDocumentResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(Result<List<GuardianDocumentResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentGuardianDocuments()
    {
        // /me means current logged-in guardian.
        // The frontend does not send guardianId. The backend gets userId from JWT claims for security.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _guardianDocumentGetterService.GetCurrentGuardianDocumentsAsync(userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(Result<GuardianDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GuardianDocumentResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(Result<GuardianDocumentResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadCurrentGuardianDocument(
        [FromForm] UploadGuardianDocumentRequest request)
    {
        // multipart/form-data is used because the request contains both normal fields and a file.
        // The user id still comes from the validated JWT, not from the form body.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        await using var fileStream = request.File.OpenReadStream();
        var result = await _guardianDocumentUploaderService.UploadCurrentGuardianDocumentAsync(
            userId,
            request.DocumentType,
            fileStream,
            request.File.FileName,
            request.File.ContentType,
            request.File.Length);

        if (!result.Success)
        {
            if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(result);
            }

            return BadRequest(result);
        }

        return Ok(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        // NameIdentifier contains ApplicationUser.Id from the JWT created during login.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdClaim, out userId);
    }
}
