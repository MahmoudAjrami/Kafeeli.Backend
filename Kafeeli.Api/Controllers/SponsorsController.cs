using System.Security.Claims;
using Kafeeli.Core.DTOs.Sponsors;
using Kafeeli.Core.ServiceContracts.Sponsors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/sponsors")]
// Role-based authorization keeps this controller limited to Sponsor users. SuperAdmin is included
// so platform administrators can inspect or correct sponsor profile data when support requires it.
[Authorize(Roles = "Sponsor,SuperAdmin")]
public class SponsorsController : ControllerBase
{
    private readonly ISponsorGetterService _sponsorGetterService;
    private readonly ISponsorUpdaterService _sponsorUpdaterService;

    // The controller depends on small interfaces. This follows the Interface Segregation Principle:
    // the GET endpoint uses a getter service, and the PUT endpoint uses an updater service.
    public SponsorsController(
        ISponsorGetterService sponsorGetterService,
        ISponsorUpdaterService sponsorUpdaterService)
    {
        _sponsorGetterService = sponsorGetterService;
        _sponsorUpdaterService = sponsorUpdaterService;
    }

    [HttpGet("me")]
    // IActionResult lets this action return 200 OK, 401 Unauthorized, or 404 Not Found.
    // The endpoint returns the sponsor profile for the authenticated user.
    public async Task<IActionResult> GetCurrentSponsorProfile()
    {
        // The user id comes from the validated JWT token. [Authorize] verifies the token first,
        // then ClaimTypes.NameIdentifier tells us which User row owns this request.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        // Sponsor is linked to User by UserId, so the service uses this id to find the current
        // caller's sponsor profile without accepting a sponsor id from the route.
        var result = await _sponsorGetterService.GetCurrentSponsorProfileAsync(userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPut("me")]
    // This endpoint updates the sponsor profile for the authenticated user.
    public async Task<IActionResult> UpdateCurrentSponsorProfile(UpdateSponsorProfileRequest request)
    {
        // The user id comes from the validated JWT token, not the request body, so users cannot
        // update another sponsor profile by submitting a different identifier.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        // This endpoint updates Sponsor-specific profile fields only. User login data such as
        // email, phone number, password, and full name is intentionally not handled here.
        var result = await _sponsorUpdaterService.UpdateCurrentSponsorProfileAsync(userId, request);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        // NameIdentifier contains the User.Id value that was written into the JWT during login.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdClaim, out userId);
    }
}
