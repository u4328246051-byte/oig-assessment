using UserPermissions.Domain.Enums;

namespace UserPermissions.Application.Common.Security;

public interface IPermissionService
{
    Task<HashSet<Permission>> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default);
    
    Task<HashSet<Permission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
}