using MediatR;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Roles.Commands.UpdateRole;

public record UpdateRoleCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public List<Permission> Permissions { get; init; } = new();
}
