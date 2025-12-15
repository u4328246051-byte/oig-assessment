namespace UserPermissions.Application.Common.Interfaces;

public interface IUserRoleRepository
{
    Task<HashSet<Guid>> GetRoleIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task SetUserRolesAsync(
        Guid userId,
        IReadOnlyCollection<Guid> roleIds,
        CancellationToken cancellationToken = default);
}