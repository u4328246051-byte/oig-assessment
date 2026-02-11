using MediatR;
using Microsoft.AspNetCore.Mvc;
using OigAssessment.Application.Roles.Commands.CreateRole;
using OigAssessment.Application.Roles.Commands.UpdateRole;
using OigAssessment.Application.Roles.Queries.GetAvailableRoles;
using OigAssessment.Application.Roles.Queries.GetRoleById;
using OigAssessment.Application.Roles.Queries.GetRolesList;

namespace OigAssessment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<ActionResult<RolesListVm>> GetRoles([FromQuery] Guid? organizationId, [FromQuery] string? searchTerm)
    {
        var query = new GetRolesListQuery { OrganizationId = organizationId, SearchTerm = searchTerm };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    
    [HttpGet("available")]
    public async Task<ActionResult<AvailableRolesVm>> GetAvailableRoles([FromQuery] Guid organizationId)
    {
        var result = await _mediator.Send(new GetAvailableRolesQuery(organizationId));
        return Ok(result);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoleDetailVm>> GetRole(Guid id)
    {
        var result = await _mediator.Send(new GetRoleByIdQuery(id));
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<RoleDetailVm>> CreateRole([FromBody] CreateRoleCommand command)
    {
        var roleId = await _mediator.Send(command);
        var role = await _mediator.Send(new GetRoleByIdQuery(roleId));
        return CreatedAtAction(nameof(GetRole), new { id = roleId }, role);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RoleDetailVm>> UpdateRole(Guid id, [FromBody] UpdateRoleCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");
        
        await _mediator.Send(command);
        var role = await _mediator.Send(new GetRoleByIdQuery(id));
        return Ok(role);
    }
}
