using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Roles.Queries.GetRoleForEdit;

public sealed class GetRoleForEditQueryHandler
    : IRequestHandler<GetRoleForEditQuery, RoleForEditDto?>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;

    public GetRoleForEditQueryHandler(
        IRoleRepository roleRepository,
        IRolePermissionRepository rolePermissionRepository)
    {
        _roleRepository = roleRepository;
        _rolePermissionRepository = rolePermissionRepository;
    }

    public async Task<RoleForEditDto?> Handle(GetRoleForEditQuery request, CancellationToken cancellationToken)
    {
        var role = await _roleRepository.GetByIdAsync(request.RoleId, cancellationToken);
        if (role is null)
            return null;

        var permissions = await _rolePermissionRepository.GetPermissionsAsync(role.Id, cancellationToken);

        return new RoleForEditDto
        {
            Id = role.Id,
            Name = role.Name,
            OrganizationId = role.OrganizationId,
            Permissions = permissions.OrderBy(p => (int)p).ToList()
        };
    }
}