using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Application.Roles.Commands.UpdateRole;

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    
    public UpdateRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Unit> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Role {request.Id} not found");
        
        role.Name = request.Name;
        role.UpdatedAt = DateTime.UtcNow;
        
        // Replace permissions - delete existing via ExecuteDelete to avoid concurrency issues
        await _context.RolePermissions
            .Where(rp => rp.RoleId == request.Id)
            .ExecuteDeleteAsync(cancellationToken);
        
        foreach (var permission in request.Permissions.Distinct())
        {
            _context.RolePermissions.Add(new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = role.Id,
                Permission = permission,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
