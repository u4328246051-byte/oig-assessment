using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IAvailableRolesService _availableRolesService;
    
    public UpdateUserCommandValidator(IApplicationDbContext context, IAvailableRolesService availableRolesService)
    {
        _context = context;
        _availableRolesService = availableRolesService;
        
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("User ID is required");
            
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email must be a valid email address")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters")
            .MustAsync(BeUniqueEmailWhenNotSelf).WithMessage("Email address is already in use");
            
        RuleFor(v => v.OrganizationId)
            .NotEmpty().WithMessage("Organization is required")
            .MustAsync(OrganizationExists).WithMessage("Organization does not exist");
            
        RuleFor(v => v.RoleIds)
            .MustAsync(RolesAreAvailableForOrganization).WithMessage("One or more roles are not available for this organization")
            .When(v => v.RoleIds.Count > 0);
    }
    
    private async Task<bool> RolesAreAvailableForOrganization(UpdateUserCommand command, List<Guid> roleIds, CancellationToken cancellationToken)
    {
        var availableIds = await _availableRolesService.GetAvailableRoleIdsForOrganizationAsync(command.OrganizationId, cancellationToken);
        return roleIds.All(id => availableIds.Contains(id));
    }
    
    private async Task<bool> BeUniqueEmailWhenNotSelf(UpdateUserCommand command, string email, CancellationToken cancellationToken)
    {
        return !await _context.Users.AnyAsync(u => u.Email == email && u.Id != command.Id, cancellationToken);
    }
    
    private async Task<bool> OrganizationExists(Guid organizationId, CancellationToken cancellationToken)
    {
        return await _context.Organizations.AnyAsync(o => o.Id == organizationId, cancellationToken);
    }
}
