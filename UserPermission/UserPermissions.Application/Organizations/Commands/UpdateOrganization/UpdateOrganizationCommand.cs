using MediatR;

namespace UserPermissions.Application.Organizations.Commands.UpdateOrganization;

public sealed class UpdateOrganizationCommand : IRequest<bool>
{
    public Guid OrganizationId { get; }
    public string Name { get; }
    public Guid? ParentOrganizationId { get; }

    public UpdateOrganizationCommand(Guid organizationId, string name, Guid? parentOrganizationId)
    {
        OrganizationId = organizationId;
        Name = name;
        ParentOrganizationId = parentOrganizationId;
    }
}