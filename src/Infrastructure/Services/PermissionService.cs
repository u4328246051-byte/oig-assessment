using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Infrastructure.Services;

public class PermissionService : IPermissionService
{
    private readonly IApplicationDbContext _context;
    
    public PermissionService(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<HashSet<Permission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        // Get user's organization
        var user = await _context.Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
            return new HashSet<Permission>();
        
        // Get organization hierarchy (current + ancestors)
        var orgIds = await GetOrganizationAncestorIds(user.OrganizationId, cancellationToken);
        
        // Get user's roles from these organizations
        var permissions = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r)
            .Where(r => orgIds.Contains(r.OrganizationId))
            .SelectMany(r => r.RolePermissions)
            .Select(rp => rp.Permission)
            .Distinct()
            .ToListAsync(cancellationToken);
        
        return permissions.ToHashSet();
    }
    
    public async Task<bool> HasPermissionAsync(Guid userId, Permission permission, CancellationToken cancellationToken = default)
    {
        var permissions = await GetUserPermissionsAsync(userId, cancellationToken);
        return permissions.Contains(permission);
    }
    
    private async Task<List<Guid>> GetOrganizationAncestorIds(Guid organizationId, CancellationToken cancellationToken)
    {
        var ids = new List<Guid> { organizationId };
        var currentId = organizationId;
        
        while (true)
        {
            var org = await _context.Organizations.FindAsync(new object[] { currentId }, cancellationToken);
            if (org?.ParentId == null)
                break;
            
            ids.Add(org.ParentId.Value);
            currentId = org.ParentId.Value;
        }
        
        return ids;
    }
}
