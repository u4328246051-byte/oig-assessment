using MediatR;
using UserPermissions.Domain.Enums;

namespace UserPermissions.Application.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommand : IRequest<bool>
{
    public Guid RoleId { get; }
    public string Name { get; }
    public IReadOnlyList<Permission> Permissions { get; }

    public UpdateRoleCommand(Guid roleId, string name, IReadOnlyList<Permission> permissions)
    {
        RoleId = roleId;
        Name = name;
        Permissions = permissions;
    }
}