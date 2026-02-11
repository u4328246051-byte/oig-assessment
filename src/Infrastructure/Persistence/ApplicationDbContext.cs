using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;

namespace OigAssessment.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        base.OnModelCreating(modelBuilder);
        
        // Seed data
        SeedData(modelBuilder);
    }
    
    private void SeedData(ModelBuilder modelBuilder)
    {
        var rootOrgId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var adminRoleId = Guid.Parse("00000000-0000-0000-0000-000000000002");
        var adminUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        
        // Root organization
        modelBuilder.Entity<Organization>().HasData(new Organization
        {
            Id = rootOrgId,
            Name = "Root Organization",
            ParentId = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        
        // Admin role with all permissions
        modelBuilder.Entity<Role>().HasData(new Role
        {
            Id = adminRoleId,
            Name = "Administrator",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        
        // Admin role permissions
        var permissions = Enum.GetValues<Domain.Enums.Permission>();
        var rolePermissionId = 1;
        foreach (var permission in permissions)
        {
            modelBuilder.Entity<RolePermission>().HasData(new RolePermission
            {
                Id = Guid.Parse($"00000000-0000-0000-0000-0000000000{rolePermissionId:00}"),
                RoleId = adminRoleId,
                Permission = permission,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            rolePermissionId++;
        }
        
        // Admin user
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = adminUserId,
            Name = "System Administrator",
            Email = "admin@example.com",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        
        // Assign admin role to admin user
        modelBuilder.Entity<UserRole>().HasData(new UserRole
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000020"),
            UserId = adminUserId,
            RoleId = adminRoleId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
    }
}
