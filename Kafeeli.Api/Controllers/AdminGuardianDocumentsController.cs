using System.Security.Claims;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.GuardianDocuments;
using Kafeeli.Core.ServiceContracts.GuardianDocuments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/admin/guardian-documents")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminGuardianDocumentsController : ControllerBase
{
    private readonly IAdminGuardianDocumentGetterService _adminGuardianDocumentGetterService;
    private readonly IAdminGuardianDocumentReviewService _adminGuardianDocumentReviewService;

    public AdminGuardianDocumentsController(
        IAdminGuardianDocumentGetterService adminGuardianDocumentGetterService,
        IAdminGuardianDocumentReviewService adminGuardianDocumentReviewService)
    {
        _adminGuardianDocumentGetterService = adminGuardianDocumentGetterService;
        _adminGuardianDocumentReviewService = adminGuardianDocumentReviewService;
    }

    [HttpGet("pending")]
    [ProducesResponseType(typeof(Result<List<AdminGuardianDocumentResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<List<AdminGuardianDocumentResponse>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<List<AdminGuardianDocumentResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPendingGuardianDocuments()
    {
        // Only Admin/SuperAdmin can review documents. [Authorize] enforces that before this action runs.
        var result = await _adminGuardianDocumentGetterService.GetPendingGuardianDocumentsAsync();

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPut("{documentId:guid}/approve")]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveGuardianDocument(Guid documentId)
    {
        // The frontend does not send admin id. The backend gets adminUserId from JWT claims for security.
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        var result = await _adminGuardianDocumentReviewService.ApproveGuardianDocumentAsync(
            adminUserId,
            documentId);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    [HttpPut("{documentId:guid}/reject")]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<AdminGuardianDocumentResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectGuardianDocument(
        Guid documentId,
        RejectGuardianDocumentRequest request)
    {
        // The JWT identifies which admin performed the review.
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        var result = await _adminGuardianDocumentReviewService.RejectGuardianDocumentAsync(
            adminUserId,
            documentId,
            request.RejectionReason);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    private IActionResult ToFailureResponse(Result<AdminGuardianDocumentResponse> result)
    {
        if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            return NotFound(result);
        }

        return BadRequest(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        // NameIdentifier contains ApplicationUser.Id from the JWT created during login.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdClaim, out userId);
    }
}
