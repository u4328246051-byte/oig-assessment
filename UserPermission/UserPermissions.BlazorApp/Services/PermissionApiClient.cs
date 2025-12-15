using System.Net.Http.Json;
using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public class PermissionApiClient : IPermissionApiClient
{
    private readonly HttpClient _http;

    public PermissionApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<IReadOnlyList<PermissionCatalogItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = await _http.GetFromJsonAsync<List<PermissionCatalogItem>>("api/permissions", cancellationToken);
        return result ?? new List<PermissionCatalogItem>();
    }
}