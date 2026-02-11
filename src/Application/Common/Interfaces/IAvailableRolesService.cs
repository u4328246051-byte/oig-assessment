namespace OigAssessment.Application.Common.Interfaces;

/// <summary>
/// Gets roles available for assignment - from organization and all its ancestors.
/// </summary>
public interface IAvailableRolesService
{
    Task<List<Guid>> GetAvailableRoleIdsForOrganizationAsync(Guid organizationId, CancellationToken cancellationToken = default);
}
