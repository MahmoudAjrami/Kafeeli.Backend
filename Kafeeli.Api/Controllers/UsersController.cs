using System.Security.Claims;
using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Users;
using Kafeeli.Core.ServiceContracts.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ICurrentUserGetterService _currentUserGetterService;

    public UsersController(ICurrentUserGetterService currentUserGetterService)
    {
        _currentUserGetterService = currentUserGetterService;
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(Result<CurrentUserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _currentUserGetterService.GetCurrentUserProfileAsync(userId);

        if (!result.Success)
        {
            return Unauthorized(result);
        }

        return Ok(result);
    }

    [HttpGet("me/profile")]
    [ProducesResponseType(typeof(Result<CurrentUserProfileResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        return await GetMe();
    }
}
