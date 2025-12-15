using System.Net.Http.Json;
using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public class RoleApiClient : IRoleApiClient
{
    private readonly HttpClient _httpClient;

    public RoleApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<RoleListItem>> GetRolesForOrganizationAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default)
    {
        var url = $"api/roles/by-organization/{organizationId}";
        var result = await _httpClient.GetFromJsonAsync<List<RoleListItem>>(url, cancellationToken);
        return result ?? new List<RoleListItem>();
    }
    
    public async Task<RoleForEdit?> GetRoleForEditAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var url = $"api/roles/{roleId}";
        return await _httpClient.GetFromJsonAsync<RoleForEdit>(url, cancellationToken);
    }

    public async Task UpdateRoleAsync(Guid roleId, string name, IEnumerable<string> permissions, CancellationToken cancellationToken = default)
    {
        var url = $"api/roles/{roleId}";

        var payload = new
        {
            name,
            permissions = permissions.ToArray()
        };

        var resp = await _httpClient.PutAsJsonAsync(url, payload, cancellationToken);
        resp.EnsureSuccessStatusCode();
    }
}