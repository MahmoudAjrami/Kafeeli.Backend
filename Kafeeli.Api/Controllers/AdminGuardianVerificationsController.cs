using System.Security.Claims;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/admin/guardians")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminGuardianVerificationsController : ControllerBase
{
    private readonly IAdminGuardianVerificationGetterService _adminGuardianVerificationGetterService;
    private readonly IAdminGuardianVerificationReviewService _adminGuardianVerificationReviewService;

    public AdminGuardianVerificationsController(
        IAdminGuardianVerificationGetterService adminGuardianVerificationGetterService,
        IAdminGuardianVerificationReviewService adminGuardianVerificationReviewService)
    {
        _adminGuardianVerificationGetterService = adminGuardianVerificationGetterService;
        _adminGuardianVerificationReviewService = adminGuardianVerificationReviewService;
    }

    [HttpGet("{guardianId:guid}/verification")]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGuardianVerificationStatus(Guid guardianId)
    {
        // Only Admin/SuperAdmin can inspect overall guardian verification.
        var result = await _adminGuardianVerificationGetterService.GetGuardianVerificationStatusAsync(guardianId);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    [HttpPut("{guardianId:guid}/verification/approve")]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveGuardianVerification(Guid guardianId)
    {
        // The frontend sends guardianId because admin reviews other users.
        // The backend gets adminUserId from JWT claims for audit/security.
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        var result = await _adminGuardianVerificationReviewService.ApproveGuardianVerificationAsync(
            adminUserId,
            guardianId);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    [HttpPut("{guardianId:guid}/verification/reject")]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectGuardianVerification(
        Guid guardianId,
        RejectGuardianVerificationRequest request)
    {
        if (!TryGetCurrentUserId(out var adminUserId))
        {
            return Unauthorized();
        }

        var result = await _adminGuardianVerificationReviewService.RejectGuardianVerificationAsync(
            adminUserId,
            guardianId,
            request.RejectionReason);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    [HttpPut("{guardianId:guid}/verification/recalculate")]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<GuardianVerificationStatusResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecalculateGuardianVerificationStatus(Guid guardianId)
    {
        var result = await _adminGuardianVerificationReviewService.RecalculateGuardianVerificationStatusAsync(guardianId);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    private IActionResult ToFailureResponse(Result<GuardianVerificationStatusResponse> result)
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
