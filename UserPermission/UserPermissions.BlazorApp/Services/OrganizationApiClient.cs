using System.Net.Http.Json;
using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public class OrganizationApiClient : IOrganizationApiClient
{
    private readonly HttpClient _httpClient;

    public OrganizationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<OrganizationTreeNode>> GetOrganizationTreeAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.GetFromJsonAsync<List<OrganizationTreeNode>>(
            "api/organizations/tree",
            cancellationToken);

        return result ?? new List<OrganizationTreeNode>();
    }
    
    public async Task<OrganizationForEdit?> GetForEditAsync(Guid orgId, CancellationToken ct = default)
        => await _httpClient.GetFromJsonAsync<OrganizationForEdit>($"api/organizations/{orgId}", ct);

    public async Task<IReadOnlyList<PossibleParent>> GetPossibleParentsAsync(Guid orgId, CancellationToken ct = default)
    {
        var list = await _httpClient.GetFromJsonAsync<List<PossibleParent>>($"api/organizations/{orgId}/possible-parents", ct);
        return list ?? new List<PossibleParent>();
    }

    public async Task UpdateAsync(Guid orgId, string name, Guid? parentId, CancellationToken ct = default)
    {
        var payload = new { name, parentOrganizationId = parentId };
        var resp = await _httpClient.PutAsJsonAsync($"api/organizations/{orgId}", payload, ct);
        resp.EnsureSuccessStatusCode();
    }
}