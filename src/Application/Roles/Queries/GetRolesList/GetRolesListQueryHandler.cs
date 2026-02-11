using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Roles.Queries.GetRolesList;

public class GetRolesListQueryHandler : IRequestHandler<GetRolesListQuery, RolesListVm>
{
    private readonly IApplicationDbContext _context;
    
    public GetRolesListQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<RolesListVm> Handle(GetRolesListQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Roles
            .Include(r => r.Organization)
            .Include(r => r.RolePermissions)
            .Include(r => r.UserRoles)
            .AsQueryable();
        
        if (request.OrganizationId.HasValue)
        {
            query = query.Where(r => r.OrganizationId == request.OrganizationId.Value);
        }
        
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(r => r.Name.ToLower().Contains(searchTerm));
        }
        
        var roles = await query
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                OrganizationId = r.OrganizationId,
                OrganizationName = r.Organization.Name,
                PermissionCount = r.RolePermissions.Count,
                UserCount = r.UserRoles.Count
            })
            .ToListAsync(cancellationToken);
        
        return new RolesListVm { Items = roles };
    }
}
