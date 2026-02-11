using OigAssessment.Domain.Common;

namespace OigAssessment.Domain.Entities;

/// <summary>
/// User entity
/// </summary>
public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Unique email address
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Organization this user belongs to
    /// </summary>
    public Guid OrganizationId { get; set; }
    
    /// <summary>
    /// Organization navigation property
    /// </summary>
    public Organization Organization { get; set; } = null!;
    
    /// <summary>
    /// Roles assigned to this user
    /// </summary>
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
