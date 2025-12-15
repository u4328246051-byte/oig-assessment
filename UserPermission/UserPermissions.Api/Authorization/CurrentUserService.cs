using System.Security.Claims;
using UserPermissions.Application.Common.Security;

namespace UserPermissions.Api.Authorization;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http)
    {
        _http = http;
    }

    public Guid? UserId
    {
        get
        {
            var id = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }
    
    public Guid? OrganizationId
    {
        get
        {
            var orgId = _http.HttpContext?.User?.FindFirstValue("org_id");
            return Guid.TryParse(orgId, out var guid) ? guid : null;
        }
    }
}