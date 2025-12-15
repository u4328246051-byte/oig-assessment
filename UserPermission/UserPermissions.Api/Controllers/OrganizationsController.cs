using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserPermissions.Application.Organizations.Commands.UpdateOrganization;
using UserPermissions.Application.Organizations.Queries.GetOrganizationForEdit;
using UserPermissions.Application.Organizations.Queries.GetOrganizationTree;
using UserPermissions.Application.Organizations.Queries.GetPossibleParents;


namespace UserPermissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrganizationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("tree")]
    public async Task<ActionResult<IReadOnlyList<OrganizationTreeNodeDto>>> GetTree(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetOrganizationTreeQuery(), cancellationToken);
        return Ok(result);
    }
    
    [Authorize(Policy = "Permission:ViewOrganization")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrganizationForEditDto>> Get(Guid id, CancellationToken ct)
    {
        var dto = await _mediator.Send(new GetOrganizationForEditQuery(id), ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [Authorize(Policy = "Permission:ViewOrganization")]
    [HttpGet("{id:guid}/possible-parents")]
    public async Task<ActionResult> GetPossibleParents(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetPossibleParentsQuery(id), ct);
        return Ok(result);
    }

    [Authorize(Policy = "Permission:EditOrganization")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateOrganizationRequest request, CancellationToken ct)
    {
        try
        {
            var ok = await _mediator.Send(new UpdateOrganizationCommand(id, request.Name, request.ParentOrganizationId), ct);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }
}

public record UpdateOrganizationRequest(string Name, Guid? ParentOrganizationId);