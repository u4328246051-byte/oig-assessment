using UserPermissions.BlazorApp.Models;

namespace UserPermissions.BlazorApp.Services;

public interface IOrganizationApiClient
{
    Task<IReadOnlyList<OrganizationTreeNode>> GetOrganizationTreeAsync(CancellationToken cancellationToken = default);
    
    Task<OrganizationForEdit?> GetForEditAsync(Guid orgId, CancellationToken ct = default);
    
    Task<IReadOnlyList<PossibleParent>> GetPossibleParentsAsync(Guid orgId, CancellationToken ct = default);
    
    Task UpdateAsync(Guid orgId, string name, Guid? parentId, CancellationToken ct = default);
}