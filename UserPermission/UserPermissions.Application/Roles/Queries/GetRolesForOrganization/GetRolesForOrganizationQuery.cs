using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Roles.Queries.GetRolesForOrganization;

public sealed class GetRolesForOrganizationQuery 
    : IQuery<IReadOnlyList<RoleListItemDto>>
{
    public Guid OrganizationId { get; }

    public GetRolesForOrganizationQuery(Guid organizationId)
    {
        OrganizationId = organizationId;
    }
}