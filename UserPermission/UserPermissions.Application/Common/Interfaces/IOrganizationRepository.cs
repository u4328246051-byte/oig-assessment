using UserPermissions.Domain.Entities;

namespace UserPermissions.Application.Common.Interfaces;

public interface IOrganizationRepository
{
    Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task UpdateAsync(Organization organization, CancellationToken cancellationToken = default);
}