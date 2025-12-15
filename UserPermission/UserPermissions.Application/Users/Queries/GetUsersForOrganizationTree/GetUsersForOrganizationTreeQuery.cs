using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Users.Queries.GetUsersForOrganizationTree;

public sealed class GetUsersForOrganizationTreeQuery
    : IQuery<IReadOnlyList<UserListItemDto>>
{
    public Guid OrganizationId { get; }
    public string? SearchTerm { get; }

    public GetUsersForOrganizationTreeQuery(Guid organizationId, string? searchTerm = null)
    {
        OrganizationId = organizationId;
        SearchTerm = searchTerm;
    }
}