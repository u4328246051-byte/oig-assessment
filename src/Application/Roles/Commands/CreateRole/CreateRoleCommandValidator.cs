using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Roles.Commands.CreateRole;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    private readonly IApplicationDbContext _context;
    
    public CreateRoleCommandValidator(IApplicationDbContext context)
    {
        _context = context;
        
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.OrganizationId)
            .NotEmpty().WithMessage("Organization is required")
            .MustAsync(OrganizationExists).WithMessage("Organization does not exist");
            
        RuleFor(v => v.Permissions)
            .Must(BeValidPermissions).WithMessage("All permissions must be valid enum values");
    }
    
    private async Task<bool> OrganizationExists(Guid organizationId, CancellationToken cancellationToken)
    {
        return await _context.Organizations.AnyAsync(o => o.Id == organizationId, cancellationToken);
    }
    
    private static bool BeValidPermissions(List<Domain.Enums.Permission> permissions)
    {
        return permissions.All(p => Enum.IsDefined(typeof(Domain.Enums.Permission), p));
    }
}
