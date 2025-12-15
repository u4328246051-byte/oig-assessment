namespace UserPermissions.BlazorApp.Models;

public class RoleListItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
}