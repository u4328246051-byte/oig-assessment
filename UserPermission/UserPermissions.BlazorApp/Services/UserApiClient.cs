using System.Net.Http.Json;
using System.Web;
using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public class UserApiClient : IUserApiClient
{
    private readonly HttpClient _httpClient;

    public UserApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<UserListItem>> GetUsersForOrganizationAsync(
        Guid organizationId,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var builder = new UriBuilder(_httpClient.BaseAddress + $"api/users/by-organization/{organizationId}");

        if (!string.IsNullOrWhiteSpace(search))
        {
            var query = HttpUtility.ParseQueryString(builder.Query);
            query["search"] = search;
            builder.Query = query.ToString();
        }

        var url = builder.Uri.PathAndQuery; // relative
 
        var result = await _httpClient.GetFromJsonAsync<List<UserListItem>>(url, cancellationToken);
        return result ?? new List<UserListItem>();
    }
    
    public async Task<UserForEdit?> GetUserForEditAsync(Guid userId, CancellationToken cancellationToken = default)
        => await _httpClient.GetFromJsonAsync<UserForEdit>($"api/users/{userId}", cancellationToken);

    public async Task<IReadOnlyList<AvailableRole>> GetAvailableRolesForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var result = await _httpClient.GetFromJsonAsync<List<AvailableRole>>($"api/users/{userId}/available-roles", cancellationToken);
        return result ?? new List<AvailableRole>();
    }

    public async Task UpdateUserAsync(Guid userId, string name, string email, IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            name,
            email,
            roleIds = roleIds.ToArray()
        };

        var resp = await _httpClient.PutAsJsonAsync($"api/users/{userId}", payload, cancellationToken);
        resp.EnsureSuccessStatusCode();
    }
}