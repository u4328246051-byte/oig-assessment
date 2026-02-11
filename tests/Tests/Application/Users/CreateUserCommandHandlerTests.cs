using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Users.Commands.CreateUser;
using OigAssessment.Domain.Entities;
using OigAssessment.Infrastructure.Persistence;
using Xunit;

namespace OigAssessment.Tests.Application.Users;

public class CreateUserCommandHandlerTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        var orgId = Guid.NewGuid();
        context.Organizations.Add(new Organization
        {
            Id = orgId,
            Name = "Test Org",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Handle_ShouldCreateUser_WithValidCommand()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var handler = new CreateUserCommandHandler(context);

        var command = new CreateUserCommand
        {
            Name = "John Doe",
            Email = "john@example.com",
            OrganizationId = orgId
        };

        var userId = await handler.Handle(command, CancellationToken.None);

        var user = await context.Users.FindAsync(userId);
        Assert.NotNull(user);
        Assert.Equal("John Doe", user.Name);
        Assert.Equal("john@example.com", user.Email);
        Assert.Equal(orgId, user.OrganizationId);
    }

    [Fact]
    public async Task Handle_ShouldAssignRoles_WhenRoleIdsProvided()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var roleId = Guid.NewGuid();
        context.Roles.Add(new Role
        {
            Id = roleId,
            Name = "Developer",
            OrganizationId = orgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var handler = new CreateUserCommandHandler(context);
        var command = new CreateUserCommand
        {
            Name = "Jane Doe",
            Email = "jane@example.com",
            OrganizationId = orgId,
            RoleIds = [roleId]
        };

        var userId = await handler.Handle(command, CancellationToken.None);

        var userRoles = await context.UserRoles.Where(ur => ur.UserId == userId).ToListAsync();
        Assert.Single(userRoles);
        Assert.Equal(roleId, userRoles[0].RoleId);
    }
}
