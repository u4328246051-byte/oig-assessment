using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public interface IRoleApiClient
{
    Task<IReadOnlyList<RoleListItem>> GetRolesForOrganizationAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);
    
    Task<RoleForEdit?> GetRoleForEditAsync(Guid roleId, CancellationToken cancellationToken = default);

    Task UpdateRoleAsync(Guid roleId, string name, IEnumerable<string> permissions, CancellationToken cancellationToken = default);
}