using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProblemSetController : ControllerBase
{
    private readonly IProblemSetService _service;
    
    public ProblemSetController(IProblemSetService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProblemSetDto>>> GetAll()
        => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<ActionResult<ProblemSetDto>> GetById(Guid id)
    {
        var problemSet = await _service.GetById(id);

        if (problemSet is null)
            return NotFound();

        return Ok(problemSet);
    }

    [HttpPost]
    public async Task<ActionResult<ProblemSetDto>> Create(CreateProblemSetDto dto)
        => Ok(await _service.Create(dto));

    [HttpPut("{id}")]
    public async Task<ActionResult<ProblemSetDto>> Update(Guid id, UpdateProblemSetDto dto)
        => Ok(await _service.Update(id, dto));

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.Delete(id);
        return NoContent();
    }
}