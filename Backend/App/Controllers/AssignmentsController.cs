using System.Security.Claims;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class AssignmentsController : ControllerBase
{
    private readonly AssignmentService _assignmentService;

    public AssignmentsController(AssignmentService assignmentService)
        => _assignmentService = assignmentService;



    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("groups/{groupId:guid}/assignments")]
    public async Task<ActionResult<AssignmentDto>> Create(Guid groupId, CreateAssignmentDto dto)
    {
        var assignment = await _assignmentService.Create(groupId, CurrentUserId, dto);
        return CreatedAtAction(nameof(Get), new { assignmentId = assignment.Id }, assignment);
    }

    [HttpGet("groups/{groupId:guid}/assignments")]
    public async Task<ActionResult<List<AssignmentDto>>> GetForGroup(Guid groupId)
        => await _assignmentService.GetAllForGroup(groupId, CurrentUserId);

    [HttpGet("assignments/{assignmentId:guid}")]
    public async Task<ActionResult<AssignmentDto>> Get(Guid assignmentId)
        => await _assignmentService.GetById(assignmentId, CurrentUserId);

    [HttpGet("assignments/{assignmentId:guid}/progress")]
    public async Task<ActionResult<AssignmentProgressDto>> GetProgress(Guid assignmentId)
        => await _assignmentService.GetProgress(assignmentId, CurrentUserId);

    [HttpGet("assignments/{assignmentId:guid}/results")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<List<AssignmentProgressDto>>> GetResults(Guid assignmentId)
        => await _assignmentService.GetResults(assignmentId, CurrentUserId);

    [HttpPut("assignments/{assignmentId:guid}")]
    public async Task<ActionResult<AssignmentDto>> Update(Guid assignmentId, UpdateAssignmentDto dto)
        => await _assignmentService.Update(assignmentId, CurrentUserId, dto);

    [HttpDelete("assignments/{assignmentId:guid}")]
    public async Task<IActionResult> Delete(Guid assignmentId)
    {
        await _assignmentService.Delete(assignmentId, CurrentUserId);
        return NoContent();
    }
}