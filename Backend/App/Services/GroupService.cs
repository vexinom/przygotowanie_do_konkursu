using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Services;

public class GroupService
{
    private readonly AppDbContext _context;

    public GroupService(AppDbContext context) => _context = context;


    public async Task<GroupDto> Create(Guid ownerId, CreateGroupDto dto)
    {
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

    public async Task<List<GroupDto>> GetMyGroups(Guid userId)
    {
        return await _context.Groups
            .AsNoTracking()
            .Where(g => g.Users.Any(u => u.Id == userId))
            .Select(g => new GroupDto
            {
                Id = g.Id,
                Name = g.Name,
                OwnerId = g.OwnerId,
                MemberCount = g.Users.Count
            })
            .ToListAsync();
    }

    public async Task<GroupDetailsDto> GetDetails(Guid groupId, Guid requesterId)
    {
        return await _context.Groups
            .AsNoTracking() // read only (nie śledzi zmian w pobranych danych)
            .Where(g => g.Id == groupId && g.Users.Any(u => u.Id == requesterId))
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

    public async Task AddUser(Guid groupId, Guid userId, Guid requesterId)
    {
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

    public async Task RemoveUser(Guid groupId, Guid userId, Guid requesterId)
    {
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

    public async Task Delete(Guid groupId, Guid requesterId)
    {
        var group = await _context.Groups
            .FirstOrDefaultAsync(g => g.Id == groupId)
            ?? throw new KeyNotFoundException("Group not found");

        if (group.OwnerId != requesterId)
            throw new UnauthorizedAccessException();

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
    }
}