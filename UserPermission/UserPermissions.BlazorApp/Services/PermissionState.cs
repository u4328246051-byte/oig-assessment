using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using UserPermissions.Domain.Enums;

namespace UserPermissions.BlazorApp.Services;

public class PermissionState : IPermissionState
{
    private readonly HttpClient _http;
    private bool _loaded;
    private HashSet<Permission> _perms = new();

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public PermissionState(HttpClient http)
    {
        _http = http;
    }

    public IReadOnlyCollection<Permission> Current => _perms;

    public async Task EnsureLoadedAsync(CancellationToken ct = default)
    {
        if (_loaded) return;

        var dto = await _http.GetFromJsonAsync<MyPermissionsDto>("api/me/permissions", JsonOptions, ct);
        _perms = dto?.Permissions?.ToHashSet() ?? new HashSet<Permission>();
        _loaded = true;
    }

    public bool Has(Permission permission) => _perms.Contains(permission);

    private class MyPermissionsDto
    {
        public Guid UserId { get; set; }
        public Guid? OrganizationId { get; set; }
        public Permission[] Permissions { get; set; } = Array.Empty<Permission>();
    }
}