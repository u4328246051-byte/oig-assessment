using UserPermissions.Domain.Entities;

namespace UserPermissions.Application.Common.Interfaces;

public interface IRoleRepository
{
    Task<IReadOnlyList<Role>> GetByOrganizationIdAsync(
        Guid organizationId,
        CancellationToken cancellationToken = default);

    Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Role role, CancellationToken cancellationToken = default);

    Task UpdateAsync(Role role, CancellationToken cancellationToken = default);
}