namespace UserPermissions.BlazorApp.Models;

public class UserForEdit
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string OrganizationName { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Guid> AssignedRoleIds { get; set; } = new();
}