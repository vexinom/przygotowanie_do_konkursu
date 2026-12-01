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
        Roles.Teacher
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
            return IdentityResult.Success;
        }


        var removeResult = _userManager.RemoveFromRoleAsync(user, removedRole);

        if (!removeResult.IsCompletedSuccessfully) {
            return await removeResult;
        }

        if (currentRoles.Count == 1)
        {
            var addResult = _userManager.AddToRoleAsync(user, Roles.Banned);

            if (!removeResult.IsCompletedSuccessfully) {
                return await addResult;
            }
        }
        return await removeResult;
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
