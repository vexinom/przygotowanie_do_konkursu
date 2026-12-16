using System.Security.Claims;
using Backend.Extensions;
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

    public async Task<AssignmentDto> Create(Guid groupId, ClaimsPrincipal principal, CreateAssignmentDto dto)
    {
        var requesterId = principal.GetUserId();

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

    public async Task<List<AssignmentDto>> GetAllForGroup(Guid groupId, ClaimsPrincipal principal) // pozwala pobrać wszystkie zadania grupy
    {
        var requesterId = principal.GetUserId();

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

    public async Task<AssignmentDto> GetById(Guid assignmentId, ClaimsPrincipal principal) // pozwala pobrać dowolne zadanie (np. przez admina)
    {
        var requesterId = principal.GetUserId();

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

    public async Task<AssignmentProgressDto> GetProgress(Guid assignmentId, ClaimsPrincipal principal)
        => (await LoadProgress(assignmentId, principal.GetUserId(), wholeGroup: false)).Single();

    public Task<List<AssignmentProgressDto>> GetResults(Guid assignmentId, ClaimsPrincipal principal)
        => LoadProgress(assignmentId, principal.GetUserId(), wholeGroup: true);

    private async Task<List<AssignmentProgressDto>> LoadProgress(
        Guid assignmentId, Guid requesterId, bool wholeGroup)
    {
        var assignment = await _context.Assignments
            .Where(a => a.Id == assignmentId && !a.ProblemSet.IsDeleted &&
                a.Group.Users.Any(u => u.Id == requesterId))
            .Select(a => new
            {
                a.GroupId, a.Group.OwnerId, a.DueDate,
                ProblemIds = a.ProblemSet.Problems.Where(p => !p.IsDeleted).Select(p => p.Id).ToList()
            })
            .SingleOrDefaultAsync()
            ?? throw new KeyNotFoundException("Assignment not found");

        if (wholeGroup && assignment.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can view results");

        var members = _context.Users.Where(u => u.Groups.Any(g => g.Id == assignment.GroupId));
        if (wholeGroup)
        {
            var studentIds = from ur in _context.UserRoles
                             join role in _context.Roles on ur.RoleId equals role.Id
                             where role.Name == Roles.Student
                             select ur.UserId;
            members = members.Where(u => u.Id != assignment.OwnerId && studentIds.Contains(u.Id));
        }
        else
            members = members.Where(u => u.Id == requesterId);

        var users = await members.OrderBy(u => u.UserName)
            .Select(u => new { u.Id, u.UserName }).ToListAsync();
        if (!wholeGroup && users.Count == 0)
            throw new KeyNotFoundException("Assignment not found");

        var userIds = users.Select(u => u.Id).ToArray();
        var solves = await _context.History
            .Where(h => userIds.Contains(h.UserId) && assignment.ProblemIds.Contains(h.ProblemId)
                && h.FirstSolvedAt != null)
            .Select(h => new { h.UserId, SolvedAt = h.FirstSolvedAt!.Value })
            .ToListAsync();
        var byUser = solves.ToLookup(h => h.UserId, h => h.SolvedAt);
        var now = DateTime.UtcNow;
        return users.Select(u => CalculateProgress(u.Id, u.UserName!, assignment.ProblemIds.Count,
            byUser[u.Id].ToArray(), assignment.DueDate, now)).ToList();
    }

    internal static AssignmentProgressDto CalculateProgress(Guid userId, string userName,
        int total, DateTime[] firstSolves, DateTime dueDate, DateTime now)
    {
        // Każda para użytkownik–zadanie ma jeden wpis, również dla rozwiązań sprzed zadania pracy.
        DateTime? completedAt = total > 0 && firstSolves.Length == total ? firstSolves.Max() : null;
        return new AssignmentProgressDto(userId, userName, total, firstSolves.Length,
            firstSolves.Count(date => date > dueDate), completedAt, completedAt == null && now > dueDate);
    }

    public async Task<AssignmentDto> Update(Guid assignmentId, ClaimsPrincipal principal, UpdateAssignmentDto dto)
    {
        var requesterId = principal.GetUserId();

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

    public async Task Delete(Guid assignmentId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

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
