using System.Security.Claims;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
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

    /// ===== ADMIN FUNCTIONS =====



    [Authorize(Roles = Roles.Admin)]
    [HttpGet("users")]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        => Ok(await _userService.GetAllUsers());
    [Authorize(Roles = Roles.Admin)]
    [HttpPut("users/{userId:guid}/role")]
    public async Task<IActionResult> ChangeUserRole(
        Guid userId,
        [FromBody] ChangeUserRoleDto request)
    {
        var result = await _userService.AddUserRoleAsync(
            userId,
            request.NewRole);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return NoContent();
    }
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("users/{userId:guid}/role")]
    public async Task<IActionResult> RemoveUserRole(
        Guid userId,
        [FromBody] ChangeUserRoleDto request)
    {
        var result = await _userService.RemoveUserRoleAsync(
            userId,
            request.NewRole);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return NoContent();
    }
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("users/{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var currentAdminIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(currentAdminIdString, out var currentAdminId))
            return Unauthorized();

        var result = await _userService.DeleteUserAsync(
            userId, currentAdminId);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                Errors = result.Errors.Select(e => e.Description)
            });
        }

        return NoContent();
    }
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("role-requests")]
    public async Task<IEnumerable<PendingRequestDto>> GetAllPending()
    {
        return await _userService.GetAllPending();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("role-requests/{requestId:guid}")]
    public async Task<IActionResult> ProcessRoleRequest(
        Guid requestId,
        [FromBody] ProcessRoleRequestDto request)
    {
        var result = await _userService.ProcessRoleRequestAsync(
            requestId,
            request.Accept);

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
