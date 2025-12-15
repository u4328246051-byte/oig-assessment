using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Application.Common.Security;
using UserPermissions.Infrastructure.Persistence;
using UserPermissions.Infrastructure.Repositories;
using UserPermissions.Infrastructure.Security;

namespace UserPermissions.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // For now: InMemory DB for quick dev/testing
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseInMemoryDatabase("UserPermissionsDb");
        });

        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();

        return services;
    }
}