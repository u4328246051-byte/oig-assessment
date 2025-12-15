using Microsoft.EntityFrameworkCore;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Infrastructure.Persistence;
using UserPermissions.Infrastructure.Persistence.Row;

namespace UserPermissions.Infrastructure.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly AppDbContext _db;

    public UserRoleRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<HashSet<Guid>> GetRoleIdsForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var ids = await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.RoleId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public async Task SetUserRolesAsync(Guid userId, IReadOnlyCollection<Guid> roleIds, CancellationToken cancellationToken = default)
    {
        var existing = await _db.UserRoles
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        _db.UserRoles.RemoveRange(existing);

        foreach (var roleId in roleIds.Distinct())
        {
            _db.UserRoles.Add(new UserRoleRow
            {
                UserId = userId,
                RoleId = roleId
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}