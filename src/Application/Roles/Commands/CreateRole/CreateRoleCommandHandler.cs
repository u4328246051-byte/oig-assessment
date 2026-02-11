using MediatR;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Application.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler :IRequestHandler<CreateRoleCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    
    public CreateRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            OrganizationId = request.OrganizationId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        foreach (var permission in request.Permissions)
        {
            role.RolePermissions.Add(new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = role.Id,
                Permission = permission,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        
        _context.Roles.Add(role);
        await _context.SaveChangesAsync(cancellationToken);
        
        return role.Id;
    }
}
