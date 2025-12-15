namespace UserPermissions.Application.Users.Queries.GetUserForEdit;

public class UserForEditDto
{
    public Guid Id { get; init; }
    public Guid OrganizationId { get; init; }
    public string OrganizationName { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;

    public IReadOnlyList<Guid> AssignedRoleIds { get; init; } = Array.Empty<Guid>();
}