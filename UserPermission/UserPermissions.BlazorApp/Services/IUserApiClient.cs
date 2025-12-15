using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public interface IUserApiClient
{
    Task<IReadOnlyList<UserListItem>> GetUsersForOrganizationAsync(
        Guid organizationId,
        string? search = null,
        CancellationToken cancellationToken = default);
    
    Task<UserForEdit?> GetUserForEditAsync(Guid userId, CancellationToken cancellationToken = default);
    
    Task<IReadOnlyList<AvailableRole>> GetAvailableRolesForUserAsync(Guid userId, CancellationToken cancellationToken = default);
    
    Task UpdateUserAsync(Guid userId, string name, string email, IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default);
}