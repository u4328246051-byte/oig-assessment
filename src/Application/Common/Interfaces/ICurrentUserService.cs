namespace OigAssessment.Application.Common.Interfaces;

/// <summary>
/// Service to get current user information
/// </summary>
public interface ICurrentUserService
{
    Guid GetUserId();
    Guid GetOrganizationId();
}
