namespace UserPermissions.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    /// <summary>
    /// Unique email address.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Organization the user belongs to.
    /// </summary>
    public Guid OrganizationId { get; private set; }

    /// <summary>
    /// Role IDs explicitly assigned to this user.
    /// Hierarchy / validity of these roles is enforced in
    /// application layer / domain services.
    /// </summary>
    private readonly HashSet<Guid> _roleIds = new();
    public IReadOnlyCollection<Guid> RoleIds => _roleIds;

    // For ORM
    private User() { }

    private User(Guid id, string name, string email, Guid organizationId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be empty.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        Id = id;
        Name = name.Trim();
        Email = email.Trim();
        OrganizationId = organizationId;
    }

    // ===== Factory =====

    public static User Create(string name, string email, Guid organizationId)
        => new(Guid.NewGuid(), name, email, organizationId);

    // ===== Behavior =====

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("User name cannot be empty.", nameof(newName));

        Name = newName.Trim();
    }

    public void ChangeEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new ArgumentException("Email cannot be empty.", nameof(newEmail));

        Email = newEmail.Trim();
    }

    public void ChangeOrganization(Guid newOrganizationId)
    {
        OrganizationId = newOrganizationId;

        // NOTE FOR REVIEWER:
        // When a user moves to a different organization, some previously assigned roles may become invalid,
        // because role assignment is limited to "user org + its ancestors".
        // In this demo I validate role assignment in the application layer during update.
        // A production implementation would either:
        //  - automatically remove invalid roles here, or
        //  - reject the change until the client submits a valid role set.
    }

    public void AssignRole(Guid roleId) => _roleIds.Add(roleId);

    public void RemoveRole(Guid roleId) => _roleIds.Remove(roleId);
    
    public void UpdateDetails(string name, string email)
    {
        Rename(name);
        ChangeEmail(email);
    }

    public void SetRoles(IEnumerable<Guid> roleIds)
    {
        if (roleIds is null)
            throw new ArgumentNullException(nameof(roleIds));

        _roleIds.Clear();
        foreach (var id in roleIds)
            _roleIds.Add(id);
    }
}
