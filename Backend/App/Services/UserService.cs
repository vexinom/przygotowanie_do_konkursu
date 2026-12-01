using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;

    private static readonly string[] RequestableRoles =
    {
        // Roles.Student,
        Roles.Teacher,
        Roles.Admin
    };

    public UserService(
        UserManager<AppUser> userManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<bool> RequestRoleAsync(
        Guid userId,
        string requestedRole)
    {
        if (!RequestableRoles.Contains(requestedRole))
            return false;

        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null)
            return false;

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (currentRoles.Contains(requestedRole))
            return false;

        var existingRequest = await _context.Requests
            .AnyAsync(r =>
                r.UserId == userId &&
                r.RequestedRole == requestedRole &&
                r.Status == RoleRequestStatus.Pending);

        if (existingRequest)
            return false;

        var request = new RoleRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RequestedRole = requestedRole,
            RequestedAt = DateTime.UtcNow,
            Status = RoleRequestStatus.Pending
        };

        _context.Requests.Add(request);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IdentityResult> RemoveAccountAsync(
        Guid userId)
    {
        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Description = "User not found."
            });
        }

        return await _userManager.DeleteAsync(user);
    }
}
