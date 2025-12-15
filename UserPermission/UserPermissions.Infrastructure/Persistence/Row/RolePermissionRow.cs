using UserPermissions.Domain.Enums;

namespace UserPermissions.Infrastructure.Persistence.Row;

public class RolePermissionRow
{
    public Guid RoleId { get; set; }
    public Permission Permission { get; set; }
}