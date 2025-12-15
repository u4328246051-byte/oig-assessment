namespace UserPermissions.Application.Organizations.Queries.GetOrganizationTree;

public class OrganizationTreeNodeDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid? ParentOrganizationId { get; init; }

    public List<OrganizationTreeNodeDto> Children { get; init; } = new();
}