using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Organizations.Commands.UpdateOrganization;

public class UpdateOrganizationCommandValidator : AbstractValidator<UpdateOrganizationCommand>
{
    private readonly IApplicationDbContext _context;
    
    public UpdateOrganizationCommandValidator(IApplicationDbContext context)
    {
        _context = context;
        
        RuleFor(v => v.Id)
            .NotEmpty().WithMessage("Organization ID is required");
            
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.ParentId)
            .MustAsync(ParentExistsIfProvided).WithMessage("Parent organization does not exist")
            .When(v => v.ParentId.HasValue);
            
        RuleFor(v => v)
            .Must(v => v.ParentId != v.Id).WithMessage("Cannot set organization as its own parent")
            .When(v => v.ParentId.HasValue);
    }
    
    private async Task<bool> ParentExistsIfProvided(UpdateOrganizationCommand command, Guid? parentId, CancellationToken cancellationToken)
    {
        if (!parentId.HasValue || parentId == command.Id) return true;
        return await _context.Organizations.AnyAsync(o => o.Id == parentId.Value, cancellationToken);
    }
}
