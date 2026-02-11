using MediatR;

namespace OigAssessment.Application.Users.Commands.UpdateUser;

public record UpdateUserCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public List<Guid> RoleIds { get; init; } = new();
}
