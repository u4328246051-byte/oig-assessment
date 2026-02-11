using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDetailVm>
{
    private readonly IApplicationDbContext _context;
    private readonly IPermissionService _permissionService;
    
    public GetUserByIdQueryHandler(IApplicationDbContext context, IPermissionService permissionService)
    {
        _context = context;
        _permissionService = permissionService;
    }
    
    public async Task<UserDetailVm> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Organization)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.Organization)
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"User {request.Id} not found");
        
        var permissions = await _permissionService.GetUserPermissionsAsync(user.Id, cancellationToken);
        
        return new UserDetailVm
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            OrganizationId = user.OrganizationId,
            OrganizationName = user.Organization.Name,
            Roles = user.UserRoles.Select(ur => new UserRoleDetailDto
            {
                Id = ur.Role.Id,
                Name = ur.Role.Name,
                OrganizationName = ur.Role.Organization.Name
            }).ToList(),
            Permissions = permissions.Select(p => p.ToString()).ToList(),
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
