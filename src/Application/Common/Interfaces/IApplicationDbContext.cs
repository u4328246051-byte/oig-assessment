using Microsoft.EntityFrameworkCore;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Application.Common.Interfaces;

/// <summary>
/// Application database context interface
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Organization> Organizations { get; }
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<RolePermission> RolePermissions { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
