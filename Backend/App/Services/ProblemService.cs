using Backend.Extensions;
using System.Security.Claims;
using Backend.Models;
using Backend.DTOs;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Backend.Data;

namespace Backend.Services;

public class ProblemService : IProblemService
{
    private readonly AppDbContext _context;

    public ProblemService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProblemSummaryDto>> GetAll(ClaimsPrincipal principal, ProblemFilterDto filters)
    {
        var userId = principal.GetUserId();

        var query = _context.Problems
            .Where(p => !p.IsDeleted &&
                (p.OwnerId == null || p.OwnerId == userId));

        if (filters.OwnedByMe == true)
            query = query.Where(p => p.OwnerId == userId);

        if (filters.ProblemSetId is Guid setId)
            query = query.Where(p => p.ProblemSets.Any(s => !s.IsDeleted && s.Id == setId));

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var search = filters.Search.Trim();
            query = query.Where(p => p.Content.Contains(search));
        }

        return await query
            .OrderBy(p => p.Content)
            .Select(p => new ProblemSummaryDto
            {
                Id = p.Id,
                Content = p.Content,
                AnswersCount = p.Answers.Count(a => !a.IsDeleted),
                ProblemSetIds = p.ProblemSets
                    .Select(s => s.Id)
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProblemSummaryDto>> GetAvaliable(Guid userId)
    {
        return await _context.Problems
            .Where(p => !p.IsDeleted &&
                (p.OwnerId == userId || p.OwnerId == null))
            .OrderBy(p => p.Content)
            .Select(p => new ProblemSummaryDto
            {
                Id = p.Id,
                Content = p.Content,
                AnswersCount = p.Answers.Count(a => !a.IsDeleted),
                ProblemSetIds = p.ProblemSets
                    .Where(s => !s.IsDeleted)
                    .Select(s => s.Id)
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<ProblemDto?> GetById(Guid id, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();
        var isAdmin = principal.IsInRole(Roles.Admin);

        return await _context.Problems
            .Where(p => p.Id == id && !p.IsDeleted && (isAdmin || p.OwnerId == userId))
            .Select(p => new ProblemDto
            {
                Id = p.Id,
                Content = p.Content,
                Answers = p.Answers
                    .Where(a => !a.IsDeleted)
                    .Select(a => new AnswerDto
                    {
                        Id = a.Id,
                        Content = a.Content,
                        IsCorrect = a.IsCorrect
                    })
                    .ToList(),
                ProblemSetIds = p.ProblemSets
                    .Select(s => s.Id)
                    .ToList()
            })
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Problem not found.");   
    }

    public async Task<ProblemDto> Create(ClaimsPrincipal principal, CreateProblemDto dto)
    {
        var ownerId = principal.GetUserId();

        //sprawdzenie ilości dodanych odpowiedzi jest w Dto (a przyjanmniej powinno...)
        //przynajmniej jedna musi być poprawna
        if (dto.Answers.Any(a => a.IsCorrect) == false)
        {
            throw new ValidationException("At least one answer must be correct.");
        }
    

        var problemSets = await GetProblemSetsAsync(dto.ProblemSetIds);

        var problem = new Problem
        {
            Content = dto.Content,
            IsDeleted = false,
            OwnerId = ownerId,
            ProblemSets = problemSets,
            Answers = dto.Answers.Select(a => new Answer
            {
                Content = a.Content,
                IsCorrect = a.IsCorrect,
                IsDeleted = false
            }).ToList()
        };

        _context.Problems.Add(problem);
        await _context.SaveChangesAsync();

        return new ProblemDto
        {
            Id = problem.Id,
            Content = problem.Content,
            OwnerId = ownerId,
            ProblemSetIds = problem.ProblemSets
                .Select(s => s.Id)
                .ToList(),
            Answers = problem.Answers
                .Where(a => !a.IsDeleted)
                .Select(a => new AnswerDto
                {
                    Id = a.Id,
                    Content = a.Content,
                    IsCorrect = a.IsCorrect
                })
                .ToList()
        };
    }


    public async Task<ProblemDto> Update(Guid id, UpdateProblemDto dto, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();
        var isAdmin = principal.IsInRole(Roles.Admin);

        var problem = await _context.Problems
            .Include(p => p.Answers)
            .Include(p => p.ProblemSets)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted && (isAdmin || p.OwnerId == userId));

        if (problem is null)
        {
            throw new KeyNotFoundException("Problem not found.");
        }

        if (dto.Answers.Any(a => a.IsCorrect) == false)
        {
            throw new ValidationException("At least one answer must be correct.");
        }

        problem.Content = dto.Content; //aktalizacja polecenia

        var problemSets = await GetProblemSetsAsync(dto.ProblemSetIds);
        problem.ProblemSets.Clear();
        foreach (var problemSet in problemSets)
        {
            problem.ProblemSets.Add(problemSet);
        }

        var existingAnswers = problem.Answers
            .Where(a => !a.IsDeleted)
            .ToList();
        foreach (var answerDto in dto.Answers) //aktualizacja/dodanie odpowiedzi
        {
            // Istniejąca odpowiedź
            if (answerDto.Id.HasValue)
            {
                var answer = problem.Answers
                    .FirstOrDefault(a => a.Id == answerDto.Id.Value);

                if (answer == null || answer.IsDeleted)
                    throw new KeyNotFoundException("Answer not found.");

                answer.Content = answerDto.Content;
                answer.IsCorrect = answerDto.IsCorrect;
            }
            // Nowa odpowiedź
            else
            {
                var newAnswer = new Answer
                {
                    Content = answerDto.Content,
                    IsCorrect = answerDto.IsCorrect,
                    IsDeleted = false,
                    Problem = problem
                };

                _context.Answers.Add(newAnswer);
            }
        }

        var submittedIds = dto.Answers //usuwanie odpowiedzi (wybiera id przesłanych odp)
            .Where(a => a.Id.HasValue)
            .Select(a => a.Id!.Value)
            .ToHashSet();

        foreach (var answer in existingAnswers)
        {
            if (!submittedIds.Contains(answer.Id))
            {
                answer.IsDeleted = true;
            }
        }


        await _context.SaveChangesAsync();


        return new ProblemDto
        {
            Id = problem.Id,
            Content = problem.Content,
            ProblemSetIds = problem.ProblemSets
                .Select(s => s.Id)
                .ToList(),
            Answers = problem.Answers
                .Where(a => !a.IsDeleted)
                .Select(a => new AnswerDto
                {
                    Id = a.Id,
                    Content = a.Content,
                    IsCorrect = a.IsCorrect
                })
                .ToList()
        };
    }


    public async Task Delete(Guid id, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        var problem = await _context.Problems
            .Include(p => p.Answers)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted && p.OwnerId == userId);

        if (problem == null)
        {
            throw new KeyNotFoundException("Problem not found.");
        }

        problem.IsDeleted = true;
        
        foreach (var answer in problem.Answers)
        {
            answer.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<List<ProblemSet>> GetProblemSetsAsync(IEnumerable<Guid> problemSetIds)
    {
        var requestedIds = problemSetIds.Distinct().ToList();
        var problemSets = await _context.ProblemSets
            .Where(s => !s.IsDeleted && requestedIds.Contains(s.Id))
            .ToListAsync();

        if (problemSets.Count != requestedIds.Count)
            throw new KeyNotFoundException("Problem set not found.");

        return problemSets;
    }
    
}
