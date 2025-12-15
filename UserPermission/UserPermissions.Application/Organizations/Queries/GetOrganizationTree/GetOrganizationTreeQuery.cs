using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Organizations.Queries.GetOrganizationTree;

public sealed class GetOrganizationTreeQuery : IQuery<IReadOnlyList<OrganizationTreeNodeDto>>
{
    // For now no parameters.
    // Later we could add filtering
}