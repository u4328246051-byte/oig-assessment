using OigAssessment.Domain.Common;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Domain.Entities;

/// <summary>
/// Permission assignment to a role
/// </summary>
public class RolePermission : BaseEntity
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    
    public Permission Permission { get; set; }
}
