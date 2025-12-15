namespace UserPermissions.Domain.Enums;

// NOTE FOR REVIEWER:
// Permission names should be treated as a stable “contract”. Renaming them later is a breaking change
// (role-permission records, cached permissions, and audits would need migration).
// In production I would usually add new permissions + migrate + deprecate old ones rather than renaming.
public enum Permission
{
    ViewOrganization = 1,
    EditOrganization = 2,

    ViewUserList = 10,
    AddUser = 11,
    EditUser = 12,

    ViewRoleList = 20,
    AddRole = 21,
    EditRole = 22,
}