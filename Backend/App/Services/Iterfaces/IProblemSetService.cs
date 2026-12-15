using Backend.DTOs;

namespace Backend.Services;

public interface IProblemSetService
{
    Task<IEnumerable<ProblemSetDto>> GetAll();

    Task<ProblemSetDto?> GetById(Guid id);

    Task<ProblemSetDto> Create(CreateProblemSetDto dto);

    Task<ProblemSetDto> Update(Guid id, UpdateProblemSetDto dto);

    Task Delete(Guid id);
}