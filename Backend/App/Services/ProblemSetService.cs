using System.Security.Claims;
using Backend.Extensions;
using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using System.ComponentModel.DataAnnotations;

namespace Backend.Services;

public class ProblemSetService 
{
    private readonly AppDbContext _context;
    private readonly IProblemService _problemService;

    public ProblemSetService(
        AppDbContext context,
        IProblemService problemService)
    {
        _context = context;
        _problemService = problemService;
    }
    
    public async Task<List<ProblemSetDto>> GetAll(ClaimsPrincipal principal, ProblemSetFilterDto filters)
    {
        var userId = principal.GetUserId();

        if (filters.OwnedByMe == true && filters.PublicOnly == true)
            throw new ValidationException("Nie można jednocześnie włączyć filtrów OwnedByMe i PublicOnly.");

        var query = _context.ProblemSets
            .Where(ps => !ps.IsDeleted &&
                (ps.OwnerId == null || ps.OwnerId == userId));

        if (filters.OwnedByMe == true)
            query = query.Where(ps => ps.OwnerId == userId);

        if (filters.PublicOnly == true)
            query = query.Where(ps => ps.OwnerId == null);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var search = filters.Search.Trim();
            query = query.Where(ps => ps.Name.Contains(search));
        }

        var problemSets = await query
            .AsNoTracking()
            .Include(ps => ps.Problems.Where(p => !p.IsDeleted))
            .OrderBy(ps => ps.Name)
            .ToListAsync();

        return problemSets.Select(MapToDto).ToList();
    }

    public async Task<ProblemSetDto> GetById(Guid id, ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        var problemSet = await _context.ProblemSets
            .Where(ps => !ps.IsDeleted &&
                (ps.OwnerId == null || ps.OwnerId == userId))
            .AsNoTracking()
            .Include(ps => ps.Problems.Where(p => !p.IsDeleted))
            .FirstOrDefaultAsync(ps => ps.Id == id);

        if (problemSet is null)
            throw new KeyNotFoundException("Nie znaleziono zestawu zadań.");

        return MapToDto(problemSet);
    }

    public async Task<ProblemSetDto> Create(ClaimsPrincipal principal, CreateProblemSetDto dto)
    {
        var ownerId = principal.GetUserId();

        var availableProblems = await _problemService.GetAvaliable(ownerId);

        var availableIds = availableProblems
            .Select(p => p.Id)
            .ToHashSet();

        var requestedIds = dto.ProblemIds.Distinct().ToList();

        if (requestedIds.Any(id => !availableIds.Contains(id)))
            throw new ValidationException(
                "One or more problems are unavailable."
            );

        var problems = await _context.Problems
            .Where(p => requestedIds.Contains(p.Id))
            .ToListAsync();

        var problemSet = new ProblemSet
        {
            Name = dto.Name,
            Description = dto.Description,
            OwnerId = ownerId,
            Problems = problems
        };

        _context.ProblemSets.Add(problemSet);
        await _context.SaveChangesAsync();

        return MapToDto(problemSet);
    }

    public async Task<ProblemSetDto> Update(Guid id, ClaimsPrincipal principal, UpdateProblemSetDto dto)
    {
        var requesterId = principal.GetUserId();

        var problemSet = await _context.ProblemSets
            .Include(ps => ps.Problems)
            .FirstOrDefaultAsync(ps =>
                ps.Id == id &&
                !ps.IsDeleted);

        if (problemSet is null)
            throw new KeyNotFoundException("Nie znaleziono zestawu zadań.");

        if (problemSet.OwnerId != requesterId)
            throw new UnauthorizedAccessException(
                "Nie masz uprawnień do edycji tego zestawu.");

        var availableProblems = await _problemService.GetAvaliable(requesterId);

        var availableIds = availableProblems
            .Select(p => p.Id)
            .ToHashSet();

        var requestedIds = dto.ProblemIds.Distinct().ToList();

        if (requestedIds.Any(id => !availableIds.Contains(id)))
            throw new ValidationException(
                "Jedno lub więcej zadań jest niedostępnych.");

        var problems = await _context.Problems
            .Where(p => requestedIds.Contains(p.Id))
            .ToListAsync();

        problemSet.Name = dto.Name;
        problemSet.Description = dto.Description;
        problemSet.Problems = problems;

        await _context.SaveChangesAsync();

        return MapToDto(problemSet);
    }

    public async Task Delete(Guid id, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var problemSet = await _context.ProblemSets
            .FirstOrDefaultAsync(ps =>
                ps.Id == id &&
                !ps.IsDeleted);

        if (problemSet is null)
            throw new KeyNotFoundException("Problem not found.");

        if (problemSet.OwnerId != requesterId)
            throw new UnauthorizedAccessException(
                "Nie masz uprawnień do usunięcia tego zestawu.");

        problemSet.IsDeleted = true;

        await _context.SaveChangesAsync();
    }

    private static ProblemSetDto MapToDto(ProblemSet problemSet)
    {
        var activeProblems = problemSet.Problems
            .Where(p => !p.IsDeleted)
            .ToList();

        return new ProblemSetDto
        {
            Id = problemSet.Id,
            Name = problemSet.Name,
            Description = problemSet.Description,
            OwnerId = problemSet.OwnerId,
            ProblemIds = activeProblems.Select(p => p.Id).ToList()
        };
    }
}
