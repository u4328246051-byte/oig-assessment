using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Organizations.Queries.GetOrganizationForEdit;

public sealed class GetOrganizationForEditQuery : IQuery<OrganizationForEditDto?>
{
    public Guid OrganizationId { get; }

    public GetOrganizationForEditQuery(Guid organizationId)
    {
        OrganizationId = organizationId;
    }
}