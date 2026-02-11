namespace OigAssessment.Domain.Enums;

/// <summary>
/// Static permissions for role-based access control
/// </summary>
public enum Permission
{
    // User Management
    ViewUserList = 1,
    ViewUserDetail = 2,
    AddUser = 3,
    EditUser = 4,
    DeleteUser = 5,
    
    // Role Management
    ViewRoleList = 10,
    ViewRoleDetail = 11,
    AddRole = 12,
    EditRole = 13,
    DeleteRole = 14,
    
    // Organization Management
    ViewOrganization = 20,
    EditOrganization = 21,
    AddOrganization = 22,
    DeleteOrganization = 23
}
