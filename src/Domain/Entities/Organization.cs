using OigAssessment.Domain.Common;

namespace OigAssessment.Domain.Entities;

/// <summary>
/// Organization entity with hierarchical structure
/// </summary>
public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Parent organization ID (null for root organizations)
    /// </summary>
    public Guid? ParentId { get; set; }
    
    /// <summary>
    /// Parent organization navigation property
    /// </summary>
    public Organization? Parent { get; set; }
    
    /// <summary>
    /// Child organizations
    /// </summary>
    public ICollection<Organization> Children { get; set; } = new List<Organization>();
    
    /// <summary>
    /// Users belonging to this organization
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();
    
    /// <summary>
    /// Roles defined in this organization
    /// </summary>
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}
