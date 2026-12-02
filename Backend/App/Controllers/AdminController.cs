using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }


    [HttpPut("users/{userId:guid}/role")]
    public async Task<IActionResult> ChangeUserRole(
        Guid userId,
        [FromBody] ChangeUserRoleDto request)
    {
        var result = await _adminService.AddUserRoleAsync(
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
    [HttpDelete("users/{userId:guid}/role")]
    public async Task<IActionResult> RemoveUserRole(
        Guid userId,
        [FromBody] ChangeUserRoleDto request)
    {
        var result = await _adminService.RemoveUserRoleAsync(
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

    [HttpDelete("users/{userId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userId)
    {
        var currentAdminIdString =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(currentAdminIdString, out var currentAdminId))
            return Unauthorized();

        var result = await _adminService.DeleteUserAsync(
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
    [HttpGet("role-requests")]
    public async Task<IEnumerable<PendingRequestDto>> GetAllPending()
    {
        return await _adminService.GetAllPending();
    }

    [HttpPut("role-requests/{requestId:guid}")]
    public async Task<IActionResult> ProcessRoleRequest(
        Guid requestId,
        [FromBody] ProcessRoleRequestDto request)
    {
        var result = await _adminService.ProcessRoleRequestAsync(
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
