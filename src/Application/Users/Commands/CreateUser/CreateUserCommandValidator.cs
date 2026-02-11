using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IAvailableRolesService _availableRolesService;
    
    public CreateUserCommandValidator(IApplicationDbContext context, IAvailableRolesService availableRolesService)
    {
        _context = context;
        _availableRolesService = availableRolesService;
        
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters")
            .MustAsync(BeUniqueEmail).WithMessage("Email address is already in use");
            
        RuleFor(v => v.OrganizationId)
            .NotEmpty().WithMessage("Organization is required")
            .MustAsync(OrganizationExists).WithMessage("Organization does not exist");
            
        RuleFor(v => v.RoleIds)
            .MustAsync(RolesAreAvailableForOrganization).WithMessage("One or more roles are not available for this organization")
            .When(v => v.RoleIds.Count > 0);
    }
    
    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return !await _context.Users.AnyAsync(u => u.Email == email, cancellationToken);
    }
    
    private async Task<bool> OrganizationExists(Guid organizationId, CancellationToken cancellationToken)
    {
        return await _context.Organizations.AnyAsync(o => o.Id == organizationId, cancellationToken);
    }
    
    private async Task<bool> RolesAreAvailableForOrganization(CreateUserCommand command, List<Guid> roleIds, CancellationToken cancellationToken)
    {
        var availableIds = await _availableRolesService.GetAvailableRoleIdsForOrganizationAsync(command.OrganizationId, cancellationToken);
        return roleIds.All(id => availableIds.Contains(id));
    }
}
