using Backend.Data;
using Backend.DTOs;
using Backend.Exceptions;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class AssignmentService
{
    private readonly AppDbContext _context;

    public AssignmentService(AppDbContext context) => _context = context;

    public async Task<AssignmentDto> Create(Guid groupId, Guid requesterId, CreateAssignmentDto dto)
    {
        var group = await _context.Groups
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can create assignments");

        var problemSet = await _context.ProblemSets
            .AsNoTracking()
            .FirstOrDefaultAsync(ps =>
                ps.Id == dto.ProblemSetId &&
                !ps.IsDeleted &&
                (ps.OwnerId == null || ps.OwnerId == requesterId))
            ?? throw new KeyNotFoundException("Problem set not found");

        var dueDate = dto.DueDate.ToUniversalTime();
        
        var assignment = new Assignment
        {
            GroupId = groupId,
            ProblemSetId = dto.ProblemSetId,
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dueDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();

        return new AssignmentDto
        {
            Id = assignment.Id,
            GroupId = groupId,
            Title = assignment.Title,
            Description = assignment.Description,
            ProblemSetId = problemSet.Id,
            ProblemSetName = problemSet.Name,
            CreatedAt = assignment.CreatedAt,
            DueDate = assignment.DueDate
        };
    }

    public async Task<List<AssignmentDto>> GetAllForGroup(Guid groupId, Guid requesterId) // pozwala pobrać wszystkie zadania grupy
    {
        // tylko członkowie grupy (uczniowie i właściciel) widzą jej zadania
        var isMember = await _context.Groups
            .AnyAsync(g => g.Id == groupId && g.Users.Any(u => u.Id == requesterId));

        if (!isMember)
            throw new KeyNotFoundException("Group not found");

        return await _context.Assignments
            .AsNoTracking()
            .Where(a => a.GroupId == groupId)
            .OrderBy(a => a.DueDate)
            .Select(a => new AssignmentDto
            {
                Id = a.Id,
                GroupId = a.GroupId,
                Title = a.Title,
                Description = a.Description,
                ProblemSetId = a.ProblemSetId,
                ProblemSetName = a.ProblemSet.Name,
                CreatedAt = a.CreatedAt,
                DueDate = a.DueDate
            })
            .ToListAsync();
    }

    public async Task<AssignmentDto> GetById(Guid assignmentId, Guid requesterId) // pozwala pobrać dowolne zadanie (np. przez admina)
    {
        return await _context.Assignments
            .AsNoTracking()
            .Where(a => a.Id == assignmentId && a.Group.Users.Any(u => u.Id == requesterId))
            .Select(a => new AssignmentDto
            {
                Id = a.Id,
                GroupId = a.GroupId,
                Title = a.Title,
                Description = a.Description,
                ProblemSetId = a.ProblemSetId,
                ProblemSetName = a.ProblemSet.Name,
                CreatedAt = a.CreatedAt,
                DueDate = a.DueDate
            })
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Assignment not found");
    }

    public async Task<AssignmentDto> Update(Guid assignmentId, Guid requesterId, UpdateAssignmentDto dto)
    {
        var assignment = await _context.Assignments
            .Include(a => a.Group)
            .Include(a => a.ProblemSet)
            .FirstOrDefaultAsync(a => a.Id == assignmentId)
            ?? throw new KeyNotFoundException("Assignment not found");

        if (assignment.Group.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can edit assignments");

        var dueDate = dto.DueDate.ToUniversalTime();

        assignment.Title = dto.Title;
        assignment.Description = dto.Description;
        assignment.DueDate = dueDate;

        await _context.SaveChangesAsync();

        return new AssignmentDto
        {
            Id = assignment.Id,
            GroupId = assignment.GroupId,
            Title = assignment.Title,
            Description = assignment.Description,
            ProblemSetId = assignment.ProblemSetId,
            ProblemSetName = assignment.ProblemSet.Name,
            CreatedAt = assignment.CreatedAt,
            DueDate = assignment.DueDate
        };
    }

    public async Task Delete(Guid assignmentId, Guid requesterId)
    {
        var assignment = await _context.Assignments
            .Include(a => a.Group)
            .FirstOrDefaultAsync(a => a.Id == assignmentId)
            ?? throw new KeyNotFoundException("Assignment not found");

        if (assignment.Group.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can delete assignments");

        _context.Assignments.Remove(assignment);
        await _context.SaveChangesAsync();
    }
}
