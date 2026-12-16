using Microsoft.AspNetCore.Mvc;
using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;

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

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ProblemSummaryDto>>> GetAll([FromQuery] ProblemFilterDto filters)
        => Ok(await _service.GetAll(User, filters));

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ProblemDto>> GetById(Guid id)
        => Ok(await _service.GetById(id, User));

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ProblemDto>> Create(CreateProblemDto dto)
    {
        var problem = await _service.Create(User, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = problem.Id },
            problem
        );
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<ProblemDto>> Update(Guid id, UpdateProblemDto dto)
        => Ok(await _service.Update(id, dto, User));

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.Delete(id, User);
        return NoContent();
    }
}
