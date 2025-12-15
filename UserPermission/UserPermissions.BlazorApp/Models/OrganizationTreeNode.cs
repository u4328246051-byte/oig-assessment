namespace UserPermissions.BlazorApp.Models;

public class OrganizationTreeNode
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentOrganizationId { get; set; }

    public List<OrganizationTreeNode> Children { get; set; } = new();
}