using Microsoft.AspNetCore.Mvc;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Backend.Extensions;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProblemController : ControllerBase
{
    private readonly IProblemService _service;

    public ProblemController(IProblemService service)
    {
        _service = service;
    }

    private Guid CurrentUserId => User.GetUserId();

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ProblemSummaryDto>>> GetAll([FromQuery] ProblemFilterDto filters)
        => Ok(await _service.GetAll(CurrentUserId, filters));

    [HttpGet("{id}")]
    public async Task<ActionResult<ProblemDto>> GetById(Guid id)
        => Ok(await _service.GetById(id));

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ProblemDto>> Create(CreateProblemDto dto)
    {
        var problem = await _service.Create(CurrentUserId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = problem.Id },
            problem
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ProblemDto>> Update(Guid id, UpdateProblemDto dto)
        => Ok(await _service.Update(id, dto, CurrentUserId, User.IsInRole(Roles.Admin)));

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.Delete(id, CurrentUserId);
        return NoContent();
    }
}