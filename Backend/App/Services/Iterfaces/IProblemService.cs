using System.Security.Claims;
using Backend.DTOs;

namespace Backend.Services;

public interface IProblemService
{
    Task<IEnumerable<ProblemSummaryDto>> GetAll(ClaimsPrincipal principal, ProblemFilterDto filters);

    Task<ProblemDto?> GetById(Guid id, ClaimsPrincipal principal);

    Task<ProblemDto> Create(ClaimsPrincipal principal, CreateProblemDto dto);

    Task<ProblemDto> Update(Guid id, UpdateProblemDto dto, ClaimsPrincipal principal);

    Task Delete(Guid id, ClaimsPrincipal principal);
    Task<IEnumerable<ProblemSummaryDto>> GetAvaliable(Guid userId);
}
