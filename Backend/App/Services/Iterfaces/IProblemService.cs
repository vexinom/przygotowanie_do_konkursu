using Backend.DTOs;

namespace Backend.Services;

public interface IProblemService
{
    Task<IEnumerable<ProblemSummaryDto>> GetAll(Guid userId, ProblemFilterDto filters);

    Task<ProblemDto?> GetById(Guid id);

    Task<ProblemDto> Create(Guid ownerId, CreateProblemDto dto);

    Task<ProblemDto> Update(Guid id, UpdateProblemDto dto, Guid userId, bool isAdmin);

    Task Delete(Guid id, Guid userId);
    Task<IEnumerable<ProblemSummaryDto>> GetAvaliable(Guid userId);
}