using Microsoft.EntityFrameworkCore;
using OigAssessment.Application.Users.Queries.GetUsersList;
using OigAssessment.Domain.Entities;
using OigAssessment.Infrastructure.Persistence;
using Xunit;

namespace OigAssessment.Tests.Application.Users;

public class GetUsersListQueryHandlerTests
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
    public async Task Handle_ReturnsUsers_FromOrganizationAndDescendants()
    {
        var context = CreateDbContext();
        var parentOrgId = (await context.Organizations.FirstAsync()).Id;
        var childOrgId = Guid.NewGuid();
        context.Organizations.Add(new Organization
        {
            Id = childOrgId,
            Name = "Child Org",
            ParentId = parentOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "User 1",
            Email = "user1@example.com",
            OrganizationId = parentOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "User 2",
            Email = "user2@example.com",
            OrganizationId = childOrgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var handler = new GetUsersListQueryHandler(context);
        var query = new GetUsersListQuery
        {
            OrganizationId = parentOrgId,
            PageNumber = 1,
            PageSize = 10
        };

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task Handle_FiltersBySearchTerm()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "John Smith",
            Email = "john@example.com",
            OrganizationId = orgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "Jane Doe",
            Email = "jane@example.com",
            OrganizationId = orgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var handler = new GetUsersListQueryHandler(context);
        var query = new GetUsersListQuery
        {
            OrganizationId = orgId,
            SearchTerm = "John",
            PageNumber = 1,
            PageSize = 10
        };

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Single(result.Items);
        Assert.Equal("John Smith", result.Items[0].Name);
    }

    [Fact]
    public async Task Handle_AppliesPagination()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        for (int i = 0; i < 5; i++)
        {
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Name = $"User {i}",
                Email = $"user{i}@example.com",
                OrganizationId = orgId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync();

        var handler = new GetUsersListQueryHandler(context);
        var query = new GetUsersListQuery
        {
            OrganizationId = orgId,
            PageNumber = 2,
            PageSize = 2
        };

        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(3, result.TotalPages);
    }
}
