using Microsoft.AspNetCore.Http;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Api.Services;

/// <summary>
/// Development implementation - returns admin user by default.
/// In production, integrate with your authentication system.
/// For testing: use X-User-Id header to simulate different users.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    private static readonly Guid AdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
    private static readonly Guid RootOrgId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    
    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public Guid GetUserId()
    {
        var userIdHeader = _httpContextAccessor.HttpContext?.Request.Headers["X-User-Id"].FirstOrDefault();
        if (Guid.TryParse(userIdHeader, out var userId))
            return userId;
        
        return AdminUserId;
    }
    
    public Guid GetOrganizationId()
    {
        var orgIdHeader = _httpContextAccessor.HttpContext?.Request.Headers["X-Organization-Id"].FirstOrDefault();
        if (Guid.TryParse(orgIdHeader, out var orgId))
            return orgId;
        
        return RootOrgId;
    }
}
