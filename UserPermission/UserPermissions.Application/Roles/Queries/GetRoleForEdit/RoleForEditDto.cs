using UserPermissions.Domain.Enums;

namespace UserPermissions.Application.Roles.Queries.GetRoleForEdit;

public class RoleForEditDto
{
    public Guid Id { get; init; }
    public Guid OrganizationId { get; init; }
    public string Name { get; init; } = string.Empty;
    public IReadOnlyList<Permission> Permissions { get; init; } = Array.Empty<Permission>();
}