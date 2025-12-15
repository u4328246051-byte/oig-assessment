using Microsoft.EntityFrameworkCore;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Domain.Enums;
using UserPermissions.Infrastructure.Persistence;
using UserPermissions.Infrastructure.Persistence.Row;

namespace UserPermissions.Infrastructure.Repositories;

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly AppDbContext _db;

    public RolePermissionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<HashSet<Permission>> GetPermissionsAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        var perms = await _db.RolePermissions
            .AsNoTracking()
            .Where(x => x.RoleId == roleId)
            .Select(x => x.Permission)
            .ToListAsync(cancellationToken);

        return perms.ToHashSet();
    }

    public async Task SetPermissionsAsync(
        Guid roleId,
        IReadOnlyCollection<Permission> permissions,
        CancellationToken cancellationToken = default)
    {
        // Remove old
        var existing = await _db.RolePermissions
            .Where(x => x.RoleId == roleId)
            .ToListAsync(cancellationToken);

        _db.RolePermissions.RemoveRange(existing);

        // Add new (distinct)
        foreach (var p in permissions.Distinct())
        {
            _db.RolePermissions.Add(new RolePermissionRow
            {
                RoleId = roleId,
                Permission = p
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}