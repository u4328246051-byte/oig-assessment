using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Infrastructure.Services;

public class AvailableRolesService : IAvailableRolesService
{
    private readonly IApplicationDbContext _context;
    
    public AvailableRolesService(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Guid>> GetAvailableRoleIdsForOrganizationAsync(Guid organizationId, CancellationToken cancellationToken)
    {
        var orgIds = await GetOrganizationAndAncestorIds(organizationId, cancellationToken);
        
        return await _context.Roles
            .Where(r => orgIds.Contains(r.OrganizationId))
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);
    }
    
    private async Task<List<Guid>> GetOrganizationAndAncestorIds(Guid organizationId, CancellationToken cancellationToken)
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
