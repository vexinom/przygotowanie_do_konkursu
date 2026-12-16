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

    [HttpPost]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<GroupDto>> Create(CreateGroupDto dto)
    {
        var group = await _groupService.Create(User, dto);
        return CreatedAtAction(nameof(GetDetails), new { groupId = group.Id }, group);
    }


    [HttpGet]
    public async Task<ActionResult<List<GroupDto>>> GetMyGroups()
    {
        return await _groupService.GetMyGroups(User);
    }


    [HttpGet("{groupId:guid}")]
    public async Task<ActionResult<GroupDetailsDto>> GetDetails(Guid groupId)
    {
        return await _groupService.GetDetails(groupId, User);
    }


    [HttpGet("{groupId:guid}/problem-sets")]
    public async Task<ActionResult<List<ProblemSetDto>>> GetProblemSets(Guid groupId)
    {
        return await _groupService.GetProblemSets(groupId, User);
    }

    [HttpPost("{groupId:guid}/problem-sets/{problemSetId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> AddProblemSet(Guid groupId, Guid problemSetId)
    {
        await _groupService.AddProblemSet(groupId, problemSetId, User);
        return NoContent();
    }

    [HttpDelete("{groupId:guid}/problem-sets/{problemSetId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> RemoveProblemSet(Guid groupId, Guid problemSetId)
    {
        await _groupService.RemoveProblemSet(groupId, problemSetId, User);
        return NoContent();
    }

    [HttpPost("{groupId:guid}/users/{userId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> AddUser(Guid groupId, Guid userId)
    {
        await _groupService.AddUser(groupId, userId, User);
        return NoContent();
    }


    [HttpDelete("{groupId:guid}/users/{userId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> RemoveUser(Guid groupId, Guid userId)
    {
        await _groupService.RemoveUser(groupId, userId, User);
        return NoContent();
    }


    [HttpDelete("{groupId:guid}")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<IActionResult> Delete(Guid groupId)
    {
        await _groupService.Delete(groupId, User);
        return NoContent();
    }
}
