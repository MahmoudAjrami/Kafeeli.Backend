using System.Security.Claims;
using Kafeeli.Core.DTOs.Guardians;
using Kafeeli.Core.ServiceContracts.Guardians;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/guardians")]
[Authorize(Roles = "Guardian,SuperAdmin")]
public class GuardiansController : ControllerBase
{
    private readonly IGuardianGetterService _guardianGetterService;
    private readonly IGuardianUpdaterService _guardianUpdaterService;

    // The controller depends on clear service contracts: one reads and one updates.
    public GuardiansController(
        IGuardianGetterService guardianGetterService,
        IGuardianUpdaterService guardianUpdaterService)
    {
        _guardianGetterService = guardianGetterService;
        _guardianUpdaterService = guardianUpdaterService;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentGuardianProfile()
    {
        // /me means the current logged-in guardian.
        // The frontend does not send userId. The backend gets userId from JWT claims for security.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _guardianGetterService.GetCurrentGuardianProfileAsync(userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateCurrentGuardianProfile(UpdateGuardianProfileRequest request)
    {
        // /me means the current logged-in guardian.
        // The frontend does not send userId. The backend gets userId from JWT claims for security.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _guardianUpdaterService.UpdateCurrentGuardianProfileAsync(userId, request);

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
