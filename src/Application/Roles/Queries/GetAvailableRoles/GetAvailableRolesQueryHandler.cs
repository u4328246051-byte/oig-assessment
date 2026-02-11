using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Roles.Queries.GetAvailableRoles;

public class GetAvailableRolesQueryHandler : IRequestHandler<GetAvailableRolesQuery, AvailableRolesVm>
{
    private readonly IApplicationDbContext _context;
    
    public GetAvailableRolesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<AvailableRolesVm> Handle(GetAvailableRolesQuery request, CancellationToken cancellationToken)
    {
        var orgAncestors = await GetOrganizationAncestorsWithLevel(request.OrganizationId, cancellationToken);
        var orgIds = orgAncestors.Keys.ToArray();
        
        if (orgIds.Length == 0)
            return new AvailableRolesVm { Items = new List<AvailableRoleDto>() };
        
        var roles = await LoadRolesForOrganizationsAsync(orgIds, cancellationToken);
        var items = ProjectToAvailableRoleDtos(roles, orgAncestors);
        
        return new AvailableRolesVm { Items = items };
    }
    
    private Task<List<Domain.Entities.Role>> LoadRolesForOrganizationsAsync(Guid[] orgIds, CancellationToken cancellationToken)
    {
        return _context.Roles
            .Include(r => r.Organization)
            .Where(r => orgIds.Contains(r.OrganizationId))
            .ToListAsync(cancellationToken);
    }
    
    private static List<AvailableRoleDto> ProjectToAvailableRoleDtos(
        List<Domain.Entities.Role> roles,
        Dictionary<Guid, int> orgAncestors)
    {
        return roles
            .OrderBy(r => orgAncestors[r.OrganizationId])
            .ThenBy(r => r.Name)
            .Select(r => new AvailableRoleDto
            {
                Id = r.Id,
                Name = r.Name,
                OrganizationName = r.Organization.Name,
                Level = orgAncestors[r.OrganizationId]
            })
            .ToList();
    }
    
    private async Task<Dictionary<Guid, int>> GetOrganizationAncestorsWithLevel(Guid organizationId, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, int>();
        var currentId = organizationId;
        var level = 0;
        
        while (true)
        {
            var org = await _context.Organizations.FindAsync(new object[] { currentId }, cancellationToken);
            if (org == null) break;
            
            result[org.Id] = level;
            
            if (org.ParentId == null) break;
            
            currentId = org.ParentId.Value;
            level++;
        }
        
        return result;
    }
}
