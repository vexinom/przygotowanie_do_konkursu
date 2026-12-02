using Microsoft.AspNetCore.Identity;

public interface IAdminService
{
    Task<IdentityResult> AddUserRoleAsync(
        Guid userId,
        string newRole);

    Task<IdentityResult> RemoveUserRoleAsync(
        Guid userId,
        string newRole);

    Task<IdentityResult> DeleteUserAsync(
        Guid userId,
        Guid currentAdminId);

    Task<IEnumerable<PendingRequestDto>> GetAllPending();

    Task<IdentityResult> ProcessRoleRequestAsync(
        Guid requestId,
        bool accept);
}
