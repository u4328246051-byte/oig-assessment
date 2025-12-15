using Microsoft.EntityFrameworkCore;
using UserPermissions.Application.Common.Security;
using UserPermissions.Domain.Enums;
using UserPermissions.Infrastructure.Persistence;

namespace UserPermissions.Infrastructure.Security;

public class PermissionService : IPermissionService
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public PermissionService(AppDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<HashSet<Permission>> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default)
    {
        if (_currentUser.UserId is null)
            return new HashSet<Permission>();

        var roleIds = await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == _currentUser.UserId.Value)
            .Select(x => x.RoleId)
            .ToListAsync(cancellationToken);

        if (roleIds.Count == 0)
            return new HashSet<Permission>();

        var permissions = await _db.RolePermissions
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.RoleId))
            .Select(x => x.Permission)
            .Distinct()
            .ToListAsync(cancellationToken);

        return permissions.ToHashSet();
    }

    public async Task<HashSet<Permission>> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var roleIds = await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.RoleId)
            .ToListAsync(cancellationToken);

        if (roleIds.Count == 0)
            return new HashSet<Permission>();

        var permissions = await _db.RolePermissions
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.RoleId))
            .Select(x => x.Permission)
            .Distinct()
            .ToListAsync(cancellationToken);

        return permissions.ToHashSet();
    }
}