using OigAssessment.Domain.Common;

namespace OigAssessment.Domain.Entities;

/// <summary>
/// Role entity belonging to an organization
/// </summary>
public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Organization this role belongs to
    /// </summary>
    public Guid OrganizationId { get; set; }
    
    /// <summary>
    /// Organization navigation property
    /// </summary>
    public Organization Organization { get; set; } = null!;
    
    /// <summary>
    /// Permissions assigned to this role
    /// </summary>
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    
    /// <summary>
    /// Users assigned to this role
    /// </summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
