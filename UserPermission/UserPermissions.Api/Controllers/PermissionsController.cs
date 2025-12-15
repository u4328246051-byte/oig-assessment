using Microsoft.AspNetCore.Mvc;
using UserPermissions.Domain.Enums;

namespace UserPermissions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PermissionsController : ControllerBase
{
    [HttpGet]
    public ActionResult GetAll()
    {
        var all = Enum.GetValues<Permission>()
            .Select(p => new { Id = (int)p, Name = p.ToString() })
            .ToList();

        return Ok(all);
    }
}