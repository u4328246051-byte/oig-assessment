using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Users.Queries.GetUserForEdit;

public sealed class GetUserForEditQuery : IQuery<UserForEditDto?>
{
    public Guid UserId { get; }

    public GetUserForEditQuery(Guid userId)
    {
        UserId = userId;
    }
}