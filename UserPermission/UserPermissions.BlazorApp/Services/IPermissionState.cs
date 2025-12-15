using UserPermissions.Domain.Enums;

namespace UserPermissions.BlazorApp.Services;

public interface IPermissionState
{
    Task EnsureLoadedAsync(CancellationToken ct = default);
    bool Has(Permission permission);
    IReadOnlyCollection<Permission> Current { get; }
}