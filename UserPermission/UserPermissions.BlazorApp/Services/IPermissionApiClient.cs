using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public interface IPermissionApiClient
{
    Task<IReadOnlyList<PermissionCatalogItem>> GetAllAsync(CancellationToken cancellationToken = default);
}