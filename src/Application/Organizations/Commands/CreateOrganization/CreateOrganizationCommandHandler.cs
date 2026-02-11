using MediatR;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Application.Organizations.Commands.CreateOrganization;

public class CreateOrganizationCommandHandler : IRequestHandler<CreateOrganizationCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    
    public CreateOrganizationCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<Guid> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var org = new Organization
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            ParentId = request.ParentId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _context.Organizations.Add(org);
        await _context.SaveChangesAsync(cancellationToken);
        
        return org.Id;
    }
}
