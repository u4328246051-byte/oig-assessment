using Microsoft.AspNetCore.Mvc;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PermissionsController : ControllerBase
{
    [HttpGet]
    public ActionResult<PermissionsListVm> GetPermissions()
    {
        var permissions = Enum.GetValues<Permission>()
            .Select(p => new PermissionDto
            {
                Value = (int)p,
                Name = p.ToString(),
                Category = GetCategory(p)
            })
            .ToList();
        
        return Ok(new PermissionsListVm { Permissions = permissions });
    }
    
    private static string GetCategory(Permission p)
    {
        return (int)p switch
        {
            >= 1 and <= 9 => "User Management",
            >= 10 and <= 19 => "Role Management",
            >= 20 and <= 29 => "Organization Management",
            _ => "Other"
        };
    }
}

public class PermissionsListVm
{
    public List<PermissionDto> Permissions { get; set; } = new();
}

public class PermissionDto
{
    public int Value { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
