using Microsoft.AspNetCore.Authorization;
using UserPermissions.Application.Common.Security;

namespace UserPermissions.Api.Authorization;

public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;

    public PermissionHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var perms = await _permissionService.GetCurrentUserPermissionsAsync();
        if (perms.Contains(requirement.Permission))
            context.Succeed(requirement);
    }
}