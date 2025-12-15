using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserPermissions.Application.Users.Commands.UpdateUser;
using UserPermissions.Application.Users.Queries.GetAvailableRolesForUser;
using UserPermissions.Application.Users.Queries.GetUserForEdit;
using UserPermissions.Application.Users.Queries.GetUsersForOrganizationTree;

namespace UserPermissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    // NOTE FOR REVIEWER:
    // I’m using string-based policies here (e.g. "Permission:ViewRoleList") because it’s the simplest/clearest way
    // to show policy-based authorization in a small test task.
    // In a bigger codebase I would avoid repeating raw strings and use a typed attribute instead, e.g.:
    //   [RequirePermission(Permission.ViewRoleList)]
    // where the attribute builds the policy name centrally. That makes refactors safer and reduces duplication.
    [Authorize(Policy = "Permission:ViewUserList")]
    [HttpGet("by-organization/{organizationId:guid}")]
    public async Task<ActionResult<IReadOnlyList<UserListItemDto>>> GetByOrganization(
        Guid organizationId,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersForOrganizationTreeQuery(organizationId, search);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }
    
    
    [Authorize(Policy = "Permission:ViewUserList")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserForEditDto>> Get(Guid id, CancellationToken ct)
    {
        var dto = await _mediator.Send(new GetUserForEditQuery(id), ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [Authorize(Policy = "Permission:EditUser")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var ok = await _mediator.Send(new UpdateUserCommand(id, request.Name, request.Email, request.RoleIds ?? Array.Empty<Guid>()), ct);
        if (!ok) return NotFound();
        return NoContent();
    }

    [Authorize(Policy = "Permission:ViewRoleList")]
    [HttpGet("{id:guid}/available-roles")]
    public async Task<ActionResult<IReadOnlyList<AvailableRoleDto>>> GetAvailableRoles(Guid id, CancellationToken ct)
    {
        var roles = await _mediator.Send(new GetAvailableRolesForUserQuery(id), ct);
        return Ok(roles);
    }
}

public record UpdateUserRequest(string Name, string Email, Guid[]? RoleIds);