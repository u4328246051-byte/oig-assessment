namespace UserPermissions.Application.Organizations.Queries.GetOrganizationForEdit;

public class OrganizationForEditDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid? ParentOrganizationId { get; init; }
}