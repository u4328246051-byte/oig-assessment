using MediatR;

namespace OigAssessment.Application.Organizations.Commands.CreateOrganization;

public record CreateOrganizationCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public Guid? ParentId { get; init; }
}
