using MediatR;

namespace UserPermissions.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommand : IRequest<bool>
{
    public Guid UserId { get; }
    public string Name { get; }
    public string Email { get; }
    public IReadOnlyList<Guid> RoleIds { get; }

    public UpdateUserCommand(Guid userId, string name, string email, IReadOnlyList<Guid> roleIds)
    {
        UserId = userId;
        Name = name;
        Email = email;
        RoleIds = roleIds;
    }
}