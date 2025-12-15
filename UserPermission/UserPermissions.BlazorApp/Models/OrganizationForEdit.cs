namespace UserPermissions.BlazorApp.Models;

public class OrganizationForEdit
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentOrganizationId { get; set; }
}