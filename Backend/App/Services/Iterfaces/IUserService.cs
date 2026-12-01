using Microsoft.AspNetCore.Identity;

public interface IUserService
{
    Task<bool> RequestRoleAsync(Guid userId, string requestedRole);

    Task<IdentityResult> RemoveAccountAsync(Guid userId);
}
