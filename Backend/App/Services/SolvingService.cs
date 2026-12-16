using System.Security.Claims;
using Backend.Data;
using Backend.DTOs;
using Backend.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class SolvingService : ISolvingService
{
    private readonly AppDbContext _context;
    private readonly ProblemSelectorFactory _selectorFactory;
    private readonly IUserProgressService _progressService;

    public SolvingService(
        AppDbContext context,
        ProblemSelectorFactory selectorFactory,
        IUserProgressService progressService)
    {
        _context = context;
        _selectorFactory = selectorFactory;
        _progressService = progressService;
    }

    public async Task<ProblemToSolveDto?> GetNextProblem(
        ClaimsPrincipal principal, Guid? problemSetId = null, bool onlyUnsolved = false,
        SelectionMode selectionMode = SelectionMode.Random)
    {
        var userId = principal.GetUserId();
        if (problemSetId is Guid setId && !await _context.SolvableSetIds(userId).ContainsAsync(setId))
            throw new KeyNotFoundException("Problem set not found");

        var problems = _context.SolvableProblems(userId, problemSetId, onlyUnsolved);
        var selector = _selectorFactory.GetSelector(selectionMode);
        return await GetProblemToSolve(selector.Select(problems), userId);
    }

    private Task<ProblemToSolveDto?> GetProblemToSolve(IQueryable<Backend.Models.Problem> problems, Guid userId)
    {
        var setIds = _context.SolvableSetIds(userId);
        return problems
            .Select(p => new ProblemToSolveDto
            {
                Id = p.Id,
                Content = p.Content,
                ProblemSetIds = p.ProblemSets
                    .Where(s => setIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToList(),

                Answers = p.Answers
                    .Where(a => !a.IsDeleted)
                    .Select(a => new AnswerOptionDto { Id = a.Id, Content = a.Content })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<AnswerResultDto> SubmitAnswer(ClaimsPrincipal principal, SubmitAnswerDto dto)
    {
        var userId = principal.GetUserId();

        var correctIds = await _context.SolvableProblems(userId)
            .Where(p => p.Id == dto.ProblemId)
            .SelectMany(p => p.Answers)
            .Where(a => !a.IsDeleted && a.IsCorrect)
            .Select(a => a.Id)
            .ToListAsync();

        // Create/Update wymuszają min. jedną poprawną odpowiedź,
        // więc pusta lista oznacza brak (lub usunięcie) zadania.
        if (correctIds.Count == 0)
            throw new KeyNotFoundException("Problem not found.");

        // poprawne tylko, gdy zaznaczony zbiór == zbiór poprawnych odpowiedzi
        var isCorrect = correctIds.ToHashSet().SetEquals(dto.SelectedAnswerIds);

        await _progressService.RecordAttempt(userId, dto.ProblemId, isCorrect);

        return new AnswerResultDto
        {
            IsCorrect = isCorrect,
            CorrectAnswerIds = correctIds
        };
    }
}
