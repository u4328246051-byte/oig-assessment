using MediatR;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Roles.Commands.CreateRole;

public record CreateRoleCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public List<Permission> Permissions { get; init; } = new();
}
