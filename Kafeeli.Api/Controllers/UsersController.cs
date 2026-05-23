using System.Security.Claims;
using Kafeeli.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafeeli.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
// This controller requires a valid JWT token so we can verify authentication is wired correctly.
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ICurrentUserService _currentUserService;

    public UsersController(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    [HttpGet("me")]
    // This endpoint reads the authenticated user's data from JWT claims only.
    // It is useful for confirming what identity information was embedded in the access token.
    public IActionResult GetMe()
    {
        // ClaimTypes.NameIdentifier is the standard claim we write into the JWT for the user's database id.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var email = User.FindFirstValue(ClaimTypes.Email);
        var fullName = User.FindFirstValue(ClaimTypes.Name);

        // Roles are stored as repeated ClaimTypes.Role claims, one claim per role.
        var roles = User.FindAll(ClaimTypes.Role)
            .Select(roleClaim => roleClaim.Value)
            .ToList();

        // Missing user id means the token is invalid or does not contain the required identity claim.
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        // This response is built from token claims only, without querying the database.
        return Ok(new
        {
            userId,
            email,
            fullName,
            roles
        });
    }

    [HttpGet("me/profile")]
    public async Task<IActionResult> GetCurrentUserProfile()
    {
        // We parse the user id from ClaimTypes.NameIdentifier because the JWT has already been
        // validated by [Authorize], and this claim links the authenticated request back to the user row.
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        // Unlike /me, this endpoint loads the profile from the database. That makes it more accurate
        // for profile data because claims can become stale until the client receives a new token.
        var result = await _currentUserService.GetCurrentUserProfileAsync(userId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }
}
