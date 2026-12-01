using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("request-role")]
    public async Task<IActionResult> RequestRole(
        [FromBody] RequestRoleDto request)
    {
        var userIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdString, out var userId))
            return Unauthorized();

        var result = await _userService.RequestRoleAsync(
            userId,
            request.RequestedRole);

        if (!result)
        {
            return BadRequest(new
            {
                Message = "Role request could not be submitted."
            });
        }

        return Ok(new
        {
            Message = "Role request submitted successfully."
        });
    }

    [HttpDelete("remove-account")]
    public async Task<IActionResult> RemoveAccount()
    {
        var userIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdString, out var userId))
            return Unauthorized();

        var result = await _userService.RemoveAccountAsync(userId);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return NoContent();
    }
}
