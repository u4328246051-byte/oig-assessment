using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Application.Organizations.Commands.CreateOrganization;

public class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
{
    private readonly IApplicationDbContext _context;
    
    public CreateOrganizationCommandValidator(IApplicationDbContext context)
    {
        _context = context;
        
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
            
        RuleFor(v => v.ParentId)
            .MustAsync(ParentExistsIfProvided).WithMessage("Parent organization does not exist")
            .When(v => v.ParentId.HasValue);
    }
    
    private async Task<bool> ParentExistsIfProvided(Guid? parentId, CancellationToken cancellationToken)
    {
        if (!parentId.HasValue) return true;
        return await _context.Organizations.AnyAsync(o => o.Id == parentId.Value, cancellationToken);
    }
}
