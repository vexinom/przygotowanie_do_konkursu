
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Backend.DTOs;
using System.Security.Claims;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProblemSetController : ControllerBase
{
    private readonly ProblemSetService _service;

    public ProblemSetController(ProblemSetService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<ProblemSetDto>>> GetAll([FromQuery] ProblemSetFilterDto filters)
    {
        return Ok(await _service.GetAll(CurrentUserId, filters));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProblemSetDto>> GetById(Guid id)
    {
        var problemSet = await _service.GetById(id, CurrentUserId);
        return Ok(problemSet);
    }

    [HttpPost]
    public async Task<ActionResult<ProblemSetDto>> Create(
        CreateProblemSetDto dto)
    {
        var problemSet = await _service.Create(CurrentUserId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = problemSet.Id },
            problemSet
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProblemSetDto>> Update(
        Guid id,
        UpdateProblemSetDto dto)
    {
        var problemSet = await _service.Update(id, CurrentUserId, dto);
        return Ok(problemSet);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.Delete(id, CurrentUserId);
        return NoContent();
    }
}
