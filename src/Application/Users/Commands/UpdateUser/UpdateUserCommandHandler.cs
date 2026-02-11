using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    
    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"User with ID {request.Id} not found");
        
        user.Name = request.Name;
        user.Email = request.Email;
        user.OrganizationId = request.OrganizationId;
        user.UpdatedAt = DateTime.UtcNow;
        
        // Replace roles - delete via ExecuteDelete to avoid concurrency issues
        await _context.UserRoles
            .Where(ur => ur.UserId == request.Id)
            .ExecuteDeleteAsync(cancellationToken);
        
        foreach (var roleId in request.RoleIds.Distinct())
        {
            _context.UserRoles.Add(new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                RoleId = roleId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
