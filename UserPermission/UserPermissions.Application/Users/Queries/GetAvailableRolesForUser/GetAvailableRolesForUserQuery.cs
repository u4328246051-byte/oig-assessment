using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Users.Queries.GetAvailableRolesForUser;

public sealed class GetAvailableRolesForUserQuery : IQuery<IReadOnlyList<AvailableRoleDto>>
{
    public Guid UserId { get; }

    public GetAvailableRolesForUserQuery(Guid userId)
    {
        UserId = userId;
    }
}