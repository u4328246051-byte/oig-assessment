using Microsoft.AspNetCore.Http;
using OigAssessment.Application.Common.Interfaces;

namespace OigAssessment.Web.Services;

/// <summary>
/// Blazor Server implementation - returns admin user for development.
/// Integrate with authentication when needed.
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
    
    public Guid GetUserId() => AdminUserId;
    
    public Guid GetOrganizationId() => RootOrgId;
}
