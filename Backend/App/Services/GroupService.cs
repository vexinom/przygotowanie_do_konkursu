using System.Security.Claims;
using Backend.Extensions;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Exceptions;
using Backend.Models;

namespace Backend.Services;

public class GroupService
{
    private readonly AppDbContext _context;

    public GroupService(AppDbContext context) => _context = context;


    public async Task<GroupDto> Create(ClaimsPrincipal principal, CreateGroupDto dto)
    {
        var ownerId = principal.GetUserId();

        var owner = await _context.Users.FindAsync(ownerId)
            ?? throw new KeyNotFoundException("User not found");

        var group = new Group
        {
            OwnerId = ownerId,
            Name = dto.Name,
            Users = new List<AppUser> { owner }
        };

        _context.Groups.Add(group);
        await _context.SaveChangesAsync();

        return new GroupDto
        {
            Id = group.Id,
            Name = group.Name,
            OwnerId = group.OwnerId,
            MemberCount = group.Users.Count
        };
    }

    private IQueryable<Group> GroupsForMember(Guid userId) =>
        _context.Groups.AsNoTracking().Where(g => g.Users.Any(u => u.Id == userId));

    public async Task<List<GroupDto>> GetMyGroups(ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

        return await GroupsForMember(userId)
            .Select(g => new GroupDto
            {
                Id = g.Id,
                Name = g.Name,
                OwnerId = g.OwnerId,
                MemberCount = g.Users.Count
            })
            .ToListAsync();
    }

    public async Task<GroupDetailsDto> GetDetails(Guid groupId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        return await GroupsForMember(requesterId)
            .Where(g => g.Id == groupId)
            .Select(g => new GroupDetailsDto
            {
                Id = g.Id,
                Name = g.Name,
                OwnerId = g.OwnerId,
                Members = g.Users
                    .Select(u => new GroupMemberDto { Id = u.Id, UserName = u.UserName! })
                    .ToList(),
                MemberCount = g.Users.Count()
            })
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Group not found");
    }

    public async Task AddUser(Guid groupId, Guid userId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var group = await _context.Groups
            .Include(g => g.Users)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new UnauthorizedAccessException();

        if (group.Users.Any(u => u.Id == userId)) return;

        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found");

        group.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveUser(Guid groupId, Guid userId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var group = await _context.Groups
            .Include(g => g.Users)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new UnauthorizedAccessException();

        if (userId == group.OwnerId)
            throw new InvalidOperationException("Owner cannot be removed");

        var user = group.Users.FirstOrDefault(u => u.Id == userId);
        if (user is null) return;

        group.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(Guid groupId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new UnauthorizedAccessException();

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
    }

    public async Task<List<ProblemSetDto>> GetProblemSets(Guid groupId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        return await GroupsForMember(requesterId)
            .Where(g => g.Id == groupId)
            .Select(g => g.ProblemSets
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.Name)
                .Select(s => new ProblemSetDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    OwnerId = s.OwnerId,
                    ProblemIds = s.Problems
                        .Where(p => !p.IsDeleted)
                        .Select(p => p.Id)
                        .ToList()
                })
                .ToList())
            .FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Group not found");
    }

    public async Task AddProblemSet(Guid groupId, Guid problemSetId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var group = await _context.Groups
            .Include(g => g.ProblemSets)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can do this");

        var set = await _context.ProblemSets
            .Where(ps => !ps.IsDeleted &&
                (ps.OwnerId == null || ps.OwnerId == requesterId))
            .FirstOrDefaultAsync(s => s.Id == problemSetId)
            ?? throw new KeyNotFoundException("Problem set not found");

        if (group.ProblemSets.Any(s => s.Id == problemSetId)) return;

        group.ProblemSets.Add(set);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveProblemSet(Guid groupId, Guid problemSetId, ClaimsPrincipal principal)
    {
        var requesterId = principal.GetUserId();

        var group = await _context.Groups
            .Include(g => g.ProblemSets)
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new ForbiddenAccessException("Only the group owner can do this");

        var set = group.ProblemSets.FirstOrDefault(s => s.Id == problemSetId);
        if (set is null) return;

        group.ProblemSets.Remove(set);
        await _context.SaveChangesAsync();
    }
}
