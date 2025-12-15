using UserPermissions.Domain.Entities;
using UserPermissions.Domain.Enums;
using UserPermissions.Infrastructure.Persistence.Row;

namespace UserPermissions.Infrastructure.Persistence;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (context.Organizations.Any())
            return;

        var root = Organization.CreateRoot("Head Office");
        var north = Organization.CreateChild("Branch North", root.Id);
        var south = Organization.CreateChild("Branch South", root.Id);

        context.Organizations.AddRange(root, north, south);

        var u1 = User.Create("Alice Root", "alice@root.com", root.Id);
        var u2 = User.Create("Bob North", "bob@north.com", north.Id);
        var u3 = User.Create("Charlie South", "charlie@south.com", south.Id);

        context.Users.AddRange(u1, u2, u3);
        
        var r1 = Role.Create("Admin", root.Id);
        var r2 = Role.Create("Manager", north.Id);
        var r3 = Role.Create("Viewer", south.Id);

        context.Roles.AddRange(r1, r2, r3);
        
        // Example: make Admin have everything
        context.RolePermissions.AddRange(
            Enum.GetValues<Permission>().Select(p => new RolePermissionRow
            {
                RoleId = r1.Id,
                Permission = p
            })
        );

        // Assign Alice to Admin
        context.UserRoles.Add(new UserRoleRow { UserId = u1.Id, RoleId = r1.Id });

        context.SaveChanges();

    }
}