using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Organizations.Queries.GetOrganizationById;

public class GetOrganizationByIdQueryHandler : IRequestHandler<GetOrganizationByIdQuery, OrganizationDetailVm>
{
    private readonly IApplicationDbContext _context;
    
    public GetOrganizationByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<OrganizationDetailVm> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken)
    {
        var org = await _context.Organizations
            .Include(o => o.Parent)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Organization {request.Id} not found");
        
        var userCount = await _context.Users.CountAsync(u => u.OrganizationId == org.Id, cancellationToken);
        var roleCount = await _context.Roles.CountAsync(r => r.OrganizationId == org.Id, cancellationToken);
        
        return new OrganizationDetailVm
        {
            Id = org.Id,
            Name = org.Name,
            ParentId = org.ParentId,
            ParentName = org.Parent?.Name,
            UserCount = userCount,
            RoleCount = roleCount,
            CreatedAt = org.CreatedAt,
            UpdatedAt = org.UpdatedAt
        };
    }
}
