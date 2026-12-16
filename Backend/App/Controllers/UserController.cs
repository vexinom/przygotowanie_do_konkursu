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
        var result = await _userService.RequestRoleAsync(
            User,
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
        var result = await _userService.RemoveAccountAsync(User);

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
    [HttpGet("users/{userId:guid}")]
    public async Task<ActionResult<UserDto>> GetUser(Guid userId)
    {
        var user = await _userService.GetUser(userId);
        return user is null ? NotFound() : Ok(user);
    }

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
        var result = await _userService.DeleteUserAsync(
            userId, User);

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
