using Microsoft.EntityFrameworkCore;
using Moq;
using OigAssessment.Application.Common.Interfaces;
using OigAssessment.Application.Users.Commands.CreateUser;
using OigAssessment.Domain.Entities;
using OigAssessment.Infrastructure.Persistence;
using Xunit;

namespace OigAssessment.Tests.Application.Users;

public class CreateUserCommandValidatorTests
{
    private static IApplicationDbContext CreateDbContext()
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
    public async Task Should_HaveError_When_NameIsEmpty()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var availableRoles = new Mock<IAvailableRolesService>();
        availableRoles.Setup(x => x.GetAvailableRoleIdsForOrganizationAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());

        var validator = new CreateUserCommandValidator(context, availableRoles.Object);
        var command = new CreateUserCommand
        {
            Name = "",
            Email = "test@example.com",
            OrganizationId = orgId
        };

        var result = await validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateUserCommand.Name));
    }

    [Fact]
    public async Task Should_HaveError_When_EmailIsInvalid()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var availableRoles = new Mock<IAvailableRolesService>();
        availableRoles.Setup(x => x.GetAvailableRoleIdsForOrganizationAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());

        var validator = new CreateUserCommandValidator(context, availableRoles.Object);
        var command = new CreateUserCommand
        {
            Name = "Test User",
            Email = "invalid-email",
            OrganizationId = orgId
        };

        var result = await validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateUserCommand.Email));
    }

    [Fact]
    public async Task Should_HaveError_When_EmailAlreadyExists()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "Existing",
            Email = "existing@example.com",
            OrganizationId = orgId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var availableRoles = new Mock<IAvailableRolesService>();
        availableRoles.Setup(x => x.GetAvailableRoleIdsForOrganizationAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());

        var validator = new CreateUserCommandValidator(context, availableRoles.Object);
        var command = new CreateUserCommand
        {
            Name = "New User",
            Email = "existing@example.com",
            OrganizationId = orgId
        };

        var result = await validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateUserCommand.Email));
    }

    [Fact]
    public async Task Should_HaveError_When_OrganizationDoesNotExist()
    {
        var context = CreateDbContext();
        var availableRoles = new Mock<IAvailableRolesService>();
        availableRoles.Setup(x => x.GetAvailableRoleIdsForOrganizationAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());

        var validator = new CreateUserCommandValidator(context, availableRoles.Object);
        var command = new CreateUserCommand
        {
            Name = "Test User",
            Email = "test@example.com",
            OrganizationId = Guid.NewGuid()
        };

        var result = await validator.ValidateAsync(command);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateUserCommand.OrganizationId));
    }

    [Fact]
    public async Task Should_NotHaveErrors_When_Valid()
    {
        var context = CreateDbContext();
        var orgId = (await context.Organizations.FirstAsync()).Id;
        var availableRoles = new Mock<IAvailableRolesService>();
        availableRoles.Setup(x => x.GetAvailableRoleIdsForOrganizationAsync(orgId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Guid>());

        var validator = new CreateUserCommandValidator(context, availableRoles.Object);
        var command = new CreateUserCommand
        {
            Name = "Test User",
            Email = "unique@example.com",
            OrganizationId = orgId
        };

        var result = await validator.ValidateAsync(command);
        Assert.True(result.IsValid);
    }
}
