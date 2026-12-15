using System.Security.Claims;
using Backend.DTOs;

namespace Backend.Services;

public interface ISolvingService
{
    Task<ProblemToSolveDto?> GetNextProblem(ClaimsPrincipal principal);
    Task<ProblemToSolveDto?> GetNextProblemInProblemSet(ClaimsPrincipal principal, Guid problemSetId);
    Task<AnswerResultDto> SubmitAnswer(ClaimsPrincipal principal, SubmitAnswerDto dto);
}
