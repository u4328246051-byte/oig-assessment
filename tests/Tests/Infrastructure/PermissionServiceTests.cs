using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Domain.Entities;
using OigAssessment.Domain.Enums;
using OigAssessment.Infrastructure.Persistence;
using OigAssessment.Infrastructure.Services;
using Xunit;

namespace OigAssessment.Tests.Infrastructure;

public class PermissionServiceTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        return context;
    }

    [Fact]
    public async Task GetUserPermissionsAsync_ReturnsEmpty_WhenUserNotFound()
    {
        var context = CreateDbContext();
        var service = new PermissionService(context);

        var permissions = await service.GetUserPermissionsAsync(Guid.NewGuid());

        Assert.Empty(permissions);
    }

    [Fact]
    public async Task GetUserPermissionsAsync_ReturnsPermissions_FromUserRoles()
    {
        var context = CreateDbContext();
        var rootOrgId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        context.Organizations.Add(new Organization
        {
            Id = rootOrgId,
            Name = "Root",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = userId,
            Name = "Test",
            Email = "test@test.com",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Roles.Add(new Role
        {
            Id = roleId,
            Name = "Admin",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.UserRoles.Add(new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.RolePermissions.Add(new RolePermission
        {
            Id = Guid.NewGuid(),
            RoleId = roleId,
            Permission = Permission.ViewUserList,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new PermissionService(context);
        var permissions = await service.GetUserPermissionsAsync(userId);

        Assert.Contains(Permission.ViewUserList, permissions);
    }

    [Fact]
    public async Task HasPermissionAsync_ReturnsTrue_WhenUserHasPermission()
    {
        var context = CreateDbContext();
        var rootOrgId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        context.Organizations.Add(new Organization
        {
            Id = rootOrgId,
            Name = "Root",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = userId,
            Name = "Test",
            Email = "test@test.com",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Roles.Add(new Role
        {
            Id = roleId,
            Name = "Admin",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.UserRoles.Add(new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.RolePermissions.Add(new RolePermission
        {
            Id = Guid.NewGuid(),
            RoleId = roleId,
            Permission = Permission.AddUser,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new PermissionService(context);
        var hasPermission = await service.HasPermissionAsync(userId, Permission.AddUser);

        Assert.True(hasPermission);
    }

    [Fact]
    public async Task HasPermissionAsync_ReturnsFalse_WhenUserDoesNotHavePermission()
    {
        var context = CreateDbContext();
        var rootOrgId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        context.Organizations.Add(new Organization
        {
            Id = rootOrgId,
            Name = "Root",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = userId,
            Name = "Test",
            Email = "test@test.com",
            OrganizationId = rootOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var service = new PermissionService(context);
        var hasPermission = await service.HasPermissionAsync(userId, Permission.DeleteUser);

        Assert.False(hasPermission);
    }
}
