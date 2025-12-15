namespace UserPermissions.Application.Roles.Queries.GetRolesForOrganization;

public class RoleListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
}