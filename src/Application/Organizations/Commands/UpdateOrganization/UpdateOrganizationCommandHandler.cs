using MediatR;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Organizations.Commands.UpdateOrganization;

public class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    
    public UpdateOrganizationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Unit> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var org = await _context.Organizations.FindAsync(new object[] { request.Id }, cancellationToken)
            ?? throw new KeyNotFoundException($"Organization {request.Id} not found");
        
        if (request.ParentId == request.Id)
            throw new InvalidOperationException("Cannot set organization as its own parent");
        
        if (request.ParentId.HasValue)
        {
            var wouldCreateCycle = await WouldCreateCycle(request.Id, request.ParentId.Value, cancellationToken);
            if (wouldCreateCycle)
                throw new InvalidOperationException("Circular reference detected in organization hierarchy");
        }
        
        org.Name = request.Name;
        org.ParentId = request.ParentId;
        org.UpdatedAt = DateTime.UtcNow;
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
    
    private async Task<bool> WouldCreateCycle(Guid orgId, Guid newParentId, CancellationToken cancellationToken)
    {
        var currentId = newParentId;
        
        while (true)
        {
            if (currentId == orgId) return true;
            
            var org = await _context.Organizations.FindAsync(new object[] { currentId }, cancellationToken);
            if (org?.ParentId == null) return false;
            
            currentId = org.ParentId.Value;
        }
    }
}
