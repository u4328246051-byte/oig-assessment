using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Application.Common.Security;
using UserPermissions.Domain.Enums;

namespace UserPermissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeController : ControllerBase
{
    private readonly ICurrentUserService _currentUser;
    private readonly IPermissionService _permissionService;
    private readonly IUserRepository _userRepository;

    public MeController(ICurrentUserService currentUser, IPermissionService permissionService, IUserRepository userRepository)
    {
        _currentUser = currentUser;
        _permissionService = permissionService;
        _userRepository = userRepository;
    }

    [Authorize] // any authenticated user
    [HttpGet("permissions")]
    public async Task<ActionResult<MyPermissionsDto>> GetPermissions(CancellationToken ct)
    {
        if (_currentUser.UserId is null)
            return Unauthorized();

        var userId = _currentUser.UserId.Value;

        var perms = await _permissionService.GetUserPermissionsAsync(userId, ct);

        Guid? orgId = _currentUser.OrganizationId;
        if (orgId is null)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);
            orgId = user?.OrganizationId;
        }

        return Ok(new MyPermissionsDto
        {
            UserId = userId,
            OrganizationId = orgId,
            Permissions = perms.OrderBy(x => (int)x).ToArray()
        });
    }
}

public class MyPermissionsDto
{
    public Guid UserId { get; set; }
    public Guid? OrganizationId { get; set; }
    public Permission[] Permissions { get; set; } = Array.Empty<Permission>();
}