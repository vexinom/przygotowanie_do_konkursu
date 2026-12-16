using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/solving")]
[Authorize]
public class SolvingController : ControllerBase
{
    private readonly ISolvingService _solvingService;

    public SolvingController(ISolvingService solvingService)
        => _solvingService = solvingService;


    [HttpGet("next")]
    [ProducesResponseType<ProblemToSolveDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status501NotImplemented)]
    public async Task<ActionResult<ProblemToSolveDto>> Next(
        [FromQuery] Guid? problemSetId = null,
        [FromQuery] bool onlyUnsolved = false,
        [FromQuery] SelectionMode selectionMode = SelectionMode.Random)
    {
        var problem = await _solvingService.GetNextProblem(User, problemSetId, onlyUnsolved, selectionMode);
        return problem is null ? NoContent() : Ok(problem);
    }

    [HttpPost("answer")]
    public async Task<ActionResult<AnswerResultDto>> Answer(SubmitAnswerDto dto)
        => Ok(await _solvingService.SubmitAnswer(User, dto));
}
