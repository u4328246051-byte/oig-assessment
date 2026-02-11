using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Organizations.Queries.GetOrganizationHierarchy;

public class GetOrganizationHierarchyQueryHandler : IRequestHandler<GetOrganizationHierarchyQuery, OrganizationNodeDto>
{
    private readonly IApplicationDbContext _context;
    
    public GetOrganizationHierarchyQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<OrganizationNodeDto> Handle(GetOrganizationHierarchyQuery request, CancellationToken cancellationToken)
    {
        var allOrgs = await _context.Organizations
            .Include(o => o.Users)
            .Include(o => o.Roles)
            .ToListAsync(cancellationToken);
        
        var rootOrg = request.RootId.HasValue
            ? allOrgs.FirstOrDefault(o => o.Id == request.RootId.Value)
            : allOrgs.FirstOrDefault(o => o.ParentId == null);
        
        if (rootOrg == null)
            throw new KeyNotFoundException("Root organization not found");
        
        return BuildHierarchy(rootOrg, allOrgs, 0);
    }
    
    private OrganizationNodeDto BuildHierarchy(Domain.Entities.Organization org, List<Domain.Entities.Organization> allOrgs, int level)
    {
        var node = new OrganizationNodeDto
        {
            Id = org.Id,
            Name = org.Name,
            ParentId = org.ParentId,
            Level = level,
            UserCount = org.Users.Count,
            RoleCount = org.Roles.Count
        };
        
        var children = allOrgs.Where(o => o.ParentId == org.Id).ToList();
        foreach (var child in children)
        {
            node.Children.Add(BuildHierarchy(child, allOrgs, level + 1));
        }
        
        return node;
    }
}
