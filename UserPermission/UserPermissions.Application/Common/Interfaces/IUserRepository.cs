using UserPermissions.Domain.Entities;

namespace UserPermissions.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<IReadOnlyList<User>> GetByOrganizationIdsAsync(
        IReadOnlyCollection<Guid> organizationIds,
        CancellationToken cancellationToken = default);
    
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}