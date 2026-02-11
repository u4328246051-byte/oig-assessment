using MediatR;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Users.Commands.CreateUser;

public record CreateUserCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public List<Guid> RoleIds { get; init; } = new();
}
