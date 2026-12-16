using System.Security.Claims;
using Backend.Extensions;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class UserService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;
    private readonly SignInManager<AppUser> _signInManager;

    private static readonly string[] ValidRoles = Roles.AllRoles;

    private static readonly string[] RequestableRoles =
    {
        // Roles.Student,
        Roles.Teacher,
        Roles.Admin
    };

    public UserService(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    public async Task<bool> RequestRoleAsync(
        ClaimsPrincipal principal,
        string requestedRole)
    {
        var userId = principal.GetUserId();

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
        ClaimsPrincipal principal)
    {
        var userId = principal.GetUserId();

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

    /// ================ ADMIN ZONE =================

public async Task<List<UserDto>> GetAllUsers()
{
    var users = _userManager.Users.ToList();

    var userDtos = new List<UserDto>();

    foreach (var user in users)
    {
        var roles = await _userManager.GetRolesAsync(user);

        userDtos.Add(new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            UserName = user.UserName!,
            Roles = roles.ToList(),
            EmalConfirmed = user.EmailConfirmed
        });
    }

    return userDtos;
}

    public async Task<UserDto?> GetUser(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email!,
            UserName = user.UserName!,
            Roles = roles.ToList(),
            EmalConfirmed = user.EmailConfirmed
        };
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
        ClaimsPrincipal principal)
    {
        var currentAdminId = principal.GetUserId();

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
