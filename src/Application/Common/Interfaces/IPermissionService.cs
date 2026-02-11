using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Common.Interfaces;

/// <summary>
/// Service for permission resolution
/// </summary>
public interface IPermissionService
{
    Task<HashSet<Permission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> HasPermissionAsync(Guid userId, Permission permission, CancellationToken cancellationToken = default);
}
