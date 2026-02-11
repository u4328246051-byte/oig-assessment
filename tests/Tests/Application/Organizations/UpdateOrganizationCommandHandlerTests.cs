using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Organizations.Commands.UpdateOrganization;
using OigAssessment.Domain.Entities;
using OigAssessment.Infrastructure.Persistence;
using Xunit;

namespace OigAssessment.Tests.Application.Organizations;

public class UpdateOrganizationCommandHandlerTests
{
    private static ApplicationDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        var rootId = Guid.NewGuid();
        var childId = Guid.NewGuid();
        context.Organizations.Add(new Organization
        {
            Id = rootId,
            Name = "Root",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Organizations.Add(new Organization
        {
            Id = childId,
            Name = "Child",
            ParentId = rootId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Handle_Throws_WhenSettingSelfAsParent()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var handler = new UpdateOrganizationCommandHandler(context);

        var command = new UpdateOrganizationCommand
        {
            Id = orgId,
            Name = "Updated",
            ParentId = orgId
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_Throws_WhenCreatingCircularReference()
    {
        var context = CreateDbContext();
        var rootOrg = await context.Organizations.FirstAsync(o => o.Name == "Root");
        var childOrg = await context.Organizations.FirstAsync(o => o.Name == "Child");

        var handler = new UpdateOrganizationCommandHandler(context);
        var command = new UpdateOrganizationCommand
        {
            Id = rootOrg.Id,
            Name = "Root",
            ParentId = childOrg.Id
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_UpdatesOrganization_WhenValid()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var handler = new UpdateOrganizationCommandHandler(context);

        var command = new UpdateOrganizationCommand
        {
            Id = orgId,
            Name = "Updated Name",
            ParentId = null
        };

        await handler.Handle(command, CancellationToken.None);

        var org = await context.Organizations.FindAsync(orgId);
        Assert.NotNull(org);
        Assert.Equal("Updated Name", org.Name);
    }
}
