using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Roles.Queries.GetRoleForEdit;

public sealed class GetRoleForEditQuery : IQuery<RoleForEditDto?>
{
    public Guid RoleId { get; }

    public GetRoleForEditQuery(Guid roleId)
    {
        RoleId = roleId;
    }
}