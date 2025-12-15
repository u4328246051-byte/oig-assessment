using UserPermissions.Domain.Enums;

namespace UserPermissions.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    /// <summary>
    /// Organization that owns this role.
    /// </summary>
    public Guid OrganizationId { get; private set; }

    private readonly HashSet<Permission> _permissions = new();
    public IReadOnlyCollection<Permission> Permissions => _permissions;

    // For ORM
    private Role() { }

    private Role(Guid id, string name, Guid organizationId, IEnumerable<Permission>? permissions = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name cannot be empty.", nameof(name));

        Id = id;
        Name = name.Trim();
        OrganizationId = organizationId;

        if (permissions is not null)
        {
            foreach (var p in permissions)
                _permissions.Add(p);
        }
    }

    // ===== Factory methods =====

    public static Role Create(string name, Guid organizationId, IEnumerable<Permission>? permissions = null)
        => new(Guid.NewGuid(), name, organizationId, permissions);

    // ===== Behavior =====

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Role name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void SetPermissions(IEnumerable<Permission> permissions)
    {
        if (permissions is null)
            throw new ArgumentNullException(nameof(permissions));

        _permissions.Clear();
        foreach (var permission in permissions)
            _permissions.Add(permission);
    }

    public void AddPermission(Permission permission) => _permissions.Add(permission);

    public void RemovePermission(Permission permission) => _permissions.Remove(permission);
}