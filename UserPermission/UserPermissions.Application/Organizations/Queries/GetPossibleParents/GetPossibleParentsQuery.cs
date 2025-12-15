using UserPermissions.Application.Abstractions.Messaging;

namespace UserPermissions.Application.Organizations.Queries.GetPossibleParents;

public sealed class GetPossibleParentsQuery : IQuery<IReadOnlyList<PossibleParentDto>>
{
    public Guid OrganizationId { get; }

    public GetPossibleParentsQuery(Guid organizationId)
    {
        OrganizationId = organizationId;
    }
}