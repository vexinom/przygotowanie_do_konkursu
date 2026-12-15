using Backend.DTOs;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Backend.Data;

namespace Backend.Services;

public class ProblemSetService : IProblemSetService
{
    private readonly AppDbContext _context;

    public ProblemSetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProblemSetDto>> GetAll()
    {
        return await _context.ProblemSets
            .Where(c => !c.IsDeleted)
            .Select(c => new ProblemSetDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .ToListAsync();
        } 

    public async Task<ProblemSetDto?> GetById(Guid id)
    {
        return await _context.ProblemSets
            .Where(c => !c.IsDeleted && c.Id == id)
            .Select(c => new ProblemSetDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            })
            .FirstOrDefaultAsync();
    } 

    public async Task<ProblemSetDto> Create(CreateProblemSetDto dto)
    {
        var problemSet = new ProblemSet
        {
            Name = dto.Name,
            Description = dto.Description!
        };

        _context.Add(problemSet);
        await _context.SaveChangesAsync();

        return new ProblemSetDto
        {
            Id = problemSet.Id,
            Name = dto.Name,
            Description = dto.Description
        };
    } 

    public async Task<ProblemSetDto> Update(Guid id, UpdateProblemSetDto dto)
    {
        var problemSet = await _context.ProblemSets
            .FirstOrDefaultAsync(c => !c.IsDeleted && c.Id == id)
            ?? throw new KeyNotFoundException("Problem not found.");
        
        problemSet.Name = dto.Name;
        problemSet.Description = dto.Description;

        await _context.SaveChangesAsync();
        
        return new ProblemSetDto
        {
            Id = problemSet.Id,
            Name = problemSet.Name,
            Description = problemSet.Description  
        };
    } 

    public async Task Delete(Guid id)
    {
        var problem = await _context.ProblemSets
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted)
            ?? throw new KeyNotFoundException("Problem not found.");
        
        problem.IsDeleted = true;
        await _context.SaveChangesAsync();
    }
}