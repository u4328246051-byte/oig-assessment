using UserPermissions.Domain.Enums;

namespace UserPermissions.Application.Common.Interfaces;

public interface IRolePermissionRepository
{
    Task<HashSet<Permission>> GetPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default);

    Task SetPermissionsAsync(
        Guid roleId,
        IReadOnlyCollection<Permission> permissions,
        CancellationToken cancellationToken = default);
}