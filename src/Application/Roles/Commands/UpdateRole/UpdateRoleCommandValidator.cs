using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Roles.Commands.UpdateRole;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    private readonly IApplicationDbContext _context;
    
    public UpdateRoleCommandValidator(IApplicationDbContext context)
    {
        _context = context;
        
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Role ID is required");
            
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.Permissions)
            .Must(BeValidPermissions).WithMessage("All permissions must be valid enum values");
    }
    
    private static bool BeValidPermissions(List<Domain.Enums.Permission> permissions)
    {
        return permissions.All(p => Enum.IsDefined(typeof(Domain.Enums.Permission), p));
    }
}
