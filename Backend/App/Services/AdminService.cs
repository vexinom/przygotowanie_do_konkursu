using System.Diagnostics;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ObjectPool;

public class AdminService : IAdminService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly AppDbContext _context;

    private static readonly string[] ValidRoles =
    {
        Roles.Admin,
        Roles.Student,
        Roles.Teacher,
        Roles.Banned
    };

    public AdminService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    public async Task<IEnumerable<PendingRequestDto>> GetAllPending()
    {
        return await _context.Requests
            .Where(r => r.Status == RoleRequestStatus.Pending)
            .Select(r => new PendingRequestDto
            {
                Id = r.Id,
                RequesterId = r.UserId,
                RequestedRole = r.RequestedRole
            })
            .ToListAsync();

    }
    public async Task<IdentityResult> AddUserRoleAsync(
        Guid userId,
        string newRole)
    {
        if (!ValidRoles.Contains(newRole))
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Invalid role."
                });
        }

        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "User not found."
                });
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (currentRoles.Contains(newRole))
        {
            return IdentityResult.Success;
        }

        return await _userManager.AddToRoleAsync(user, newRole);
    }

    public async Task<IdentityResult> RemoveUserRoleAsync(
        Guid userId,
        string removedRole)
    {
        if (!ValidRoles.Contains(removedRole))
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Invalid role."
                });
        }

        var user = await _userManager.FindByIdAsync(
            userId.ToString());

        if (user == null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "User not found."
                });
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        if (!currentRoles.Contains(removedRole))
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "User doesn't have the role."
                }
            );
        }

        var lastRole = currentRoles.Count == 1;
        var removeResult = await _userManager.RemoveFromRoleAsync(user, removedRole);

        if (!removeResult.Succeeded) {
            return removeResult;
        }

        Console.WriteLine("\n\n\nlast role: " + lastRole + "\n\n\n");
        if (lastRole)
        {
            var addResult = await AddUserRoleAsync(userId, Roles.Banned);

            if (!addResult.Succeeded) {
                return addResult;
            }
        }
        return removeResult;
    }

    public async Task<IdentityResult> DeleteUserAsync(
        Guid userId,
        Guid currentAdminId)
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

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
            return result;

        if (userId == currentAdminId)
        {
            await _signInManager.SignOutAsync();
        }

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> ProcessRoleRequestAsync(
    Guid requestId,
    bool accept)
{
    var request = await _context.Requests
        .Where(r => r.Id == requestId)
        .FirstOrDefaultAsync();

    if (request == null)
    {
        return IdentityResult.Failed(new IdentityError
        {
            Description = "Role request not found."
        });
    }

    if (request.Status != RoleRequestStatus.Pending)
    {
        return IdentityResult.Failed(new IdentityError
        {
            Description = "This request has already been processed."
        });
    }

    if (!accept)
    {
        request.Status = RoleRequestStatus.Rejected;

        await _context.SaveChangesAsync();

        return IdentityResult.Success;
    }

    var user = await _userManager.FindByIdAsync(
        request.UserId.ToString());

    if (user == null)
    {
        return IdentityResult.Failed(new IdentityError
        {
            Description = "User not found."
        });
    }

    var roleResult = await AddUserRoleAsync(
        request.UserId,
        request.RequestedRole);

    if (!roleResult.Succeeded)
        return roleResult;

    request.Status = RoleRequestStatus.Approved;

    await _context.SaveChangesAsync();

    return IdentityResult.Success;
}
}
