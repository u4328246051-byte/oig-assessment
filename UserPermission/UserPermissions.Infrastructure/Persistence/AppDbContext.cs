using Microsoft.EntityFrameworkCore;
using UserPermissions.Domain.Entities;
using UserPermissions.Infrastructure.Persistence.Row;

namespace UserPermissions.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserRoleRow> UserRoles => Set<UserRoleRow>();
    public DbSet<RolePermissionRow> RolePermissions => Set<RolePermissionRow>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------------------------
        // Organizations (Hierarchy)
        // ---------------------------
        modelBuilder.Entity<Organization>(builder =>
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            builder.Property(o => o.ParentOrganizationId);
            
            builder.Ignore(o => o.Children);
            
            builder
                .HasOne<Organization>()
                .WithMany()
                .HasForeignKey(o => o.ParentOrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ---------------------------
        // Users
        // ---------------------------
        modelBuilder.Entity<User>(builder =>
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.OrganizationId)
                .IsRequired();
            
            builder
                .HasOne<Organization>()
                .WithMany()
                .HasForeignKey(u => u.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // NOTE:
            // RoleIds is a domain convenience property; persistence is handled via UserRoles join table.
            builder.Ignore(u => u.RoleIds);
        });

        // ---------------------------
        // Roles
        // ---------------------------
        modelBuilder.Entity<Role>(builder =>
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(r => r.OrganizationId)
                .IsRequired();
            
            builder
                .HasOne<Organization>()
                .WithMany()
                .HasForeignKey(r => r.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // NOTE:
            // Permissions is a domain convenience property; persistence is handled via RolePermissions join table.
            builder.Ignore(r => r.Permissions);
        });

        // ---------------------------
        // Join table: User <-> Role
        // ---------------------------
        modelBuilder.Entity<UserRoleRow>(builder =>
        {
            builder.HasKey(x => new { x.UserId, x.RoleId });

            builder
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------------------------
        // Join table: Role -> Permission
        // ---------------------------
        modelBuilder.Entity<RolePermissionRow>(builder =>
        {
            builder.HasKey(x => new { x.RoleId, x.Permission });

            builder
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
