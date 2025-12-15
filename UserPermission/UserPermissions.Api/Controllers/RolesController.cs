using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Application.Roles.Commands.UpdateRole;
using UserPermissions.Application.Roles.Queries.GetRoleForEdit;
using UserPermissions.Application.Roles.Queries.GetRolesForOrganization;
using UserPermissions.Domain.Entities;
using UserPermissions.Domain.Enums;

namespace UserPermissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IRoleRepository _roleRepository;

    public RolesController(IMediator mediator, IRoleRepository roleRepository)
    {
        _mediator = mediator;
        _roleRepository = roleRepository;
    }
    
    [Authorize(Policy = "Permission:ViewRoleList")]
    [HttpGet("by-organization/{organizationId:guid}")]
    public async Task<ActionResult<IReadOnlyList<RoleListItemDto>>> GetByOrganization(
        Guid organizationId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetRolesForOrganizationQuery(organizationId), cancellationToken);
        return Ok(result);
    }
    
    [Authorize(Policy = "Permission:ViewRoleList")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoleForEditDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var dto = await _mediator.Send(new GetRoleForEditQuery(id), cancellationToken);
        if (dto is null) return NotFound();
        return Ok(dto);
    }
    
    [Authorize(Policy = "Permission:AddRole")]
    [HttpPost]
    public async Task<ActionResult> CreateRole([FromBody] CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var role = Role.Create(request.Name, request.OrganizationId);
        await _roleRepository.AddAsync(role, cancellationToken);

        return CreatedAtAction(nameof(GetByOrganization),
            new { organizationId = request.OrganizationId },
            new { role.Id });
    }
    
    [Authorize(Policy = "Permission:EditRole")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request, CancellationToken cancellationToken)
    {
        var ok = await _mediator.Send(
            new UpdateRoleCommand(id, request.Name, request.Permissions ?? Array.Empty<Permission>()),
            cancellationToken);

        if (!ok) return NotFound();
        return NoContent();
    }
}

public record CreateRoleRequest(string Name, Guid OrganizationId);

public record UpdateRoleRequest(string Name, Permission[]? Permissions);
