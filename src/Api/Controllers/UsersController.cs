using MediatR;
using Microsoft.AspNetCore.Mvc;
using OigAssessment.Application.Users.Commands.CreateUser;
using OigAssessment.Application.Users.Commands.DeleteUser;
using OigAssessment.Application.Users.Commands.UpdateUser;
using OigAssessment.Application.Users.Queries.GetUserById;
using OigAssessment.Application.Users.Queries.GetUsersList;

namespace OigAssessment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    public async Task<ActionResult<UsersListVm>> GetUsers([FromQuery] Guid? organizationId, [FromQuery] string? searchTerm, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var query = new GetUsersListQuery
        {
            OrganizationId = organizationId,
            SearchTerm = searchTerm,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDetailVm>> GetUser(Guid id)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(id));
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<UserDetailVm>> CreateUser([FromBody] CreateUserCommand command)
    {
        var userId = await _mediator.Send(command);
        var user = await _mediator.Send(new GetUserByIdQuery(userId));
        return CreatedAtAction(nameof(GetUser), new { id = userId }, user);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserDetailVm>> UpdateUser(Guid id, [FromBody] UpdateUserCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");
        
        await _mediator.Send(command);
        var user = await _mediator.Send(new GetUserByIdQuery(id));
        return Ok(user);
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        await _mediator.Send(new DeleteUserCommand(id));
        return Ok(new { message = "User deleted successfully" });
    }
}
