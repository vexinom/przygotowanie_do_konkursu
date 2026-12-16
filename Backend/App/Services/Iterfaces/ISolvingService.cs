using System.Security.Claims;
using Backend.DTOs;

namespace Backend.Services;

public interface ISolvingService
{
    Task<ProblemToSolveDto?> GetNextProblem(
        ClaimsPrincipal principal, Guid? problemSetId = null, bool onlyUnsolved = false,
        SelectionMode selectionMode = SelectionMode.Random);
    Task<AnswerResultDto> SubmitAnswer(ClaimsPrincipal principal, SubmitAnswerDto dto);
}
