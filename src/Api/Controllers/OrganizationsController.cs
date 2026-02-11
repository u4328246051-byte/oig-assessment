using MediatR;
using Microsoft.AspNetCore.Mvc;
using OigAssessment.Application.Organizations.Commands.CreateOrganization;
using OigAssessment.Application.Organizations.Commands.UpdateOrganization;
using OigAssessment.Application.Organizations.Queries.GetOrganizationById;
using OigAssessment.Application.Organizations.Queries.GetOrganizationHierarchy;

namespace OigAssessment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationsController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public OrganizationsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet("hierarchy")]
    public async Task<ActionResult<OrganizationNodeDto>> GetHierarchy([FromQuery] Guid? rootId)
    {
        var query = new GetOrganizationHierarchyQuery { RootId = rootId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationDetailVm>> GetOrganization(Guid id)
    {
        var result = await _mediator.Send(new GetOrganizationByIdQuery(id));
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<OrganizationDetailVm>> CreateOrganization([FromBody] CreateOrganizationCommand command)
    {
        var orgId = await _mediator.Send(command);
        var org = await _mediator.Send(new GetOrganizationByIdQuery(orgId));
        return CreatedAtAction(nameof(GetOrganization), new { id = orgId }, org);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<OrganizationDetailVm>> UpdateOrganization(Guid id, [FromBody] UpdateOrganizationCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");
        
        await _mediator.Send(command);
        var org = await _mediator.Send(new GetOrganizationByIdQuery(id));
        return Ok(org);
    }
}
