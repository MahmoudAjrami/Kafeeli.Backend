using System.Security.Claims;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Families;
using Kafeeli.Core.ServiceContracts.Families;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/families")]
[Authorize(Roles = "Guardian,SuperAdmin")]
public class FamiliesController : ControllerBase
{
    private readonly IFamilyCreatorService _familyCreatorService;
    private readonly IFamilyGetterService _familyGetterService;
    private readonly IFamilyUpdaterService _familyUpdaterService;

    public FamiliesController(
        IFamilyCreatorService familyCreatorService,
        IFamilyGetterService familyGetterService,
        IFamilyUpdaterService familyUpdaterService)
    {
        _familyCreatorService = familyCreatorService;
        _familyGetterService = familyGetterService;
        _familyUpdaterService = familyUpdaterService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateFamily(CreateFamilyRequest request)
    {
        // The backend gets userId from JWT claims for security. The frontend does not send guardianId.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _familyCreatorService.CreateFamilyAsync(userId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(Result<List<FamilyResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<List<FamilyResponse>>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<List<FamilyResponse>>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentGuardianFamilies()
    {
        // /me means families owned by the current logged-in guardian.
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _familyGetterService.GetCurrentGuardianFamiliesAsync(userId);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    [HttpGet("{familyId:guid}")]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentGuardianFamilyById(Guid familyId)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _familyGetterService.GetCurrentGuardianFamilyByIdAsync(userId, familyId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPut("{familyId:guid}")]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(Result<FamilyResponse>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCurrentGuardianFamily(
        Guid familyId,
        UpdateFamilyRequest request)
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _familyUpdaterService.UpdateCurrentGuardianFamilyAsync(userId, familyId, request);

        if (!result.Success)
        {
            return ToFailureResponse(result);
        }

        return Ok(result);
    }

    private IActionResult ToFailureResponse<T>(Result<T> result)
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
