using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Roles.Queries.GetRoleById;

public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleDetailVm>
{
    private readonly IApplicationDbContext _context;
    
    public GetRoleByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<RoleDetailVm> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _context.Roles
            .Include(r => r.Organization)
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Role {request.Id} not found");
        
        return new RoleDetailVm
        {
            Id = role.Id,
            Name = role.Name,
            OrganizationId = role.OrganizationId,
            OrganizationName = role.Organization.Name,
            Permissions = role.RolePermissions.Select(rp => rp.Permission).ToList(),
            CreatedAt = role.CreatedAt,
            UpdatedAt = role.UpdatedAt
        };
    }
}
