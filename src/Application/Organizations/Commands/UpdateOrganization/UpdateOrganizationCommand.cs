using MediatR;

namespace OigAssessment.Application.Organizations.Commands.UpdateOrganization;

public record UpdateOrganizationCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid? ParentId { get; init; }
}
