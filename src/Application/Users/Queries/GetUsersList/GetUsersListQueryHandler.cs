using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Users.Queries.GetUsersList;

public class GetUsersListQueryHandler : IRequestHandler<GetUsersListQuery, UsersListVm>
{
    private readonly IApplicationDbContext _context;
    
    public GetUsersListQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<UsersListVm> Handle(GetUsersListQuery request, CancellationToken cancellationToken)
    {
        // Get organization IDs to filter (current + descendants)
        var orgIds = await GetOrganizationIdsAsync(request.OrganizationId, cancellationToken);
        
        var query = _context.Users
            .Include(u => u.Organization)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Where(u => orgIds.Contains(u.OrganizationId));
        
        // Apply search filter
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.ToLower();
            query = query.Where(u => 
                u.Name.ToLower().Contains(searchTerm) || 
                u.Email.ToLower().Contains(searchTerm));
        }
        
        var totalCount = await query.CountAsync(cancellationToken);
        
        var users = await query
            .OrderBy(u => u.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                OrganizationId = u.OrganizationId,
                OrganizationName = u.Organization.Name,
                Roles = u.UserRoles.Select(ur => new UserRoleDto
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name
                }).ToList(),
                CreatedAt = u.CreatedAt
            })
            .ToListAsync(cancellationToken);
        
        return new UsersListVm
        {
            Items = users,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };
    }
    
    private async Task<List<Guid>> GetOrganizationIdsAsync(Guid? organizationId, CancellationToken cancellationToken)
    {
        if (organizationId == null)
        {
            // Return all organizations
            return await _context.Organizations
                .Select(o => o.Id)
                .ToListAsync(cancellationToken);
        }
        
        // Get current organization + all descendants
        var ids = new List<Guid> { organizationId.Value };
        await GetDescendantOrganizationIdsRecursive(organizationId.Value, ids, cancellationToken);
        return ids;
    }
    
    private async Task GetDescendantOrganizationIdsRecursive(Guid parentId, List<Guid> ids, CancellationToken cancellationToken)
    {
        var children = await _context.Organizations
            .Where(o => o.ParentId == parentId)
            .Select(o => o.Id)
            .ToListAsync(cancellationToken);
        
        foreach (var childId in children)
        {
            ids.Add(childId);
            await GetDescendantOrganizationIdsRecursive(childId, ids, cancellationToken);
        }
    }
}
