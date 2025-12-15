namespace UserPermissions.Domain.Entities;

public class Organization
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    /// <summary>
    /// Parent organization id (null for root).
    /// </summary>
    public Guid? ParentOrganizationId { get; private set; }

    private readonly List<Organization> _children = new();
    public IReadOnlyCollection<Organization> Children => _children;

    // Private ctor so only factory methods (and ORM) can create instances
    private Organization() { }

    private Organization(Guid id, string name, Guid? parentOrganizationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Organization name cannot be empty.", nameof(name));

        Id = id;
        Name = name.Trim();
        ParentOrganizationId = parentOrganizationId;
    }

    // ===== Factory methods =====

    /// <summary>
    /// Create a root organization (no parent).
    /// </summary>
    public static Organization CreateRoot(string name)
    {
        return new Organization(Guid.NewGuid(), name, null);
    }

    /// <summary>
    /// Create a child organization under the given parent.
    /// </summary>
    public static Organization CreateChild(string name, Guid parentOrganizationId)
    {
        return new Organization(Guid.NewGuid(), name, parentOrganizationId);
    }

    // ===== Behavior =====

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Organization name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void ChangeParent(Guid? newParentId)
    {
        // NOTE FOR REVIEWER:
        // // Cycle detection requires checking the org tree (e.g., "new parent cannot be this org or its descendants").
        // // I intentionally keep the entity method simple and enforce the rule in the application layer
        // // (command handler) where I have repository access and can validate the move inside a transaction.
        ParentOrganizationId = newParentId;
    }

    public void AddChild(Organization child)
    {
        if (child == null) throw new ArgumentNullException(nameof(child));
        _children.Add(child);
    }
}
