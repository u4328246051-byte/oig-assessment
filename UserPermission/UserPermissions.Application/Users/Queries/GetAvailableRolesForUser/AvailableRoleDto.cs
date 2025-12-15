namespace UserPermissions.Application.Users.Queries.GetAvailableRolesForUser;

public class AvailableRoleDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;
}