using System.Security.Claims;
using Kafeeli.Application.DTOs.Sponsors;
using Kafeeli.Application.Interfaces.Sponsors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/sponsors")]
// Only sponsors should manage their own sponsor profile. SuperAdmin is included so platform
// administrators can inspect or correct sponsor profile data when operational support requires it.
[Authorize(Roles = "Sponsor,SuperAdmin")]
public class SponsorsController : ControllerBase
{
    private readonly ISponsorService _sponsorService;

    public SponsorsController(ISponsorService sponsorService)
    {
        _sponsorService = sponsorService;
    }

    [HttpGet("me")]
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
        var result = await _sponsorService.GetCurrentSponsorProfileAsync(userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPut("me")]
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
        var result = await _sponsorService.UpdateCurrentSponsorProfileAsync(userId, request);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdClaim, out userId);
    }
}
