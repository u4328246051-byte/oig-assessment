using MediatR;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Application.Roles.Commands.UpdateRole;

namespace UserPermissions.Application.Roles.Command.UpdateRole;

public sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, bool>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;

    public UpdateRoleCommandHandler(IRoleRepository roleRepository, IRolePermissionRepository rolePermissionRepository)
    {
        _roleRepository = roleRepository;
        _rolePermissionRepository = rolePermissionRepository;
    }

    public async Task<bool> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Role name cannot be empty.", nameof(request.Name));

        var role = await _roleRepository.GetByIdAsync(request.RoleId, cancellationToken);
        if (role is null)
            return false;

        role.Rename(request.Name);
        await _roleRepository.UpdateAsync(role, cancellationToken);

        await _rolePermissionRepository.SetPermissionsAsync(
            role.Id,
            request.Permissions,
            cancellationToken);

        return true;
    }
}