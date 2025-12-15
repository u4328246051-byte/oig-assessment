using Microsoft.AspNetCore.Authorization;
using UserPermissions.Domain.Enums;

namespace UserPermissions.Api.Authorization;

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public Permission Permission { get; }

    public PermissionRequirement(Permission permission)
    {
        Permission = permission;
    }
}