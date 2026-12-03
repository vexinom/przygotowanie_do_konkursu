using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/groups")]
public class GroupsController : ControllerBase
{
    private readonly GroupService _groupService;

    public GroupsController(GroupService groupService) => _groupService = groupService;

    // to się odczytuje za każdym wywołaniem kontrolera
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


    [HttpPost]
    public async Task<ActionResult<GroupDto>> Create(CreateGroupDto dto)
    {
        var group = await _groupService.Create(CurrentUserId, dto);
        return CreatedAtAction(nameof(GetDetails), new { groupId = group.Id }, group);
    }


    [HttpGet]
    public async Task<ActionResult<List<GroupDto>>> GetMyGroups()
    {
        return await _groupService.GetMyGroups(CurrentUserId);
    }


    [HttpGet("{groupId:guid}")]
    public async Task<ActionResult<GroupDetailsDto>> GetDetails(Guid groupId)
    {
        return await _groupService.GetDetails(groupId, CurrentUserId);
    }


    [HttpPost("{groupId:guid}/users/{userId:guid}")]
    public async Task<IActionResult> AddUser(Guid groupId, Guid userId)
    {
        await _groupService.AddUser(groupId, userId, CurrentUserId);
        return NoContent();
    }


    [HttpDelete("{groupId:guid}/users/{userId:guid}")]
    public async Task<IActionResult> RemoveUser(Guid groupId, Guid userId)
    {
        await _groupService.RemoveUser(groupId, userId, CurrentUserId);
        return NoContent();
    }


    [HttpDelete("{groupId:guid}")]
    public async Task<IActionResult> Delete(Guid groupId)
    {
        await _groupService.Delete(groupId, CurrentUserId);
        return NoContent();
    }
}