using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationRepository _orgRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRoleRepository _userRoleRepository;

    public UpdateUserCommandHandler(
        IUserRepository userRepository,
        IOrganizationRepository orgRepository,
        IRoleRepository roleRepository,
        IUserRoleRepository userRoleRepository)
    {
        _userRepository = userRepository;
        _orgRepository = orgRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null) return false;

        // minimal validation
        if (string.IsNullOrWhiteSpace(request.Name)) throw new ArgumentException("Name is required.");
        if (string.IsNullOrWhiteSpace(request.Email)) throw new ArgumentException("Email is required.");

        // Validate role assignment rule: roles must belong to user org or ancestors
        var orgs = await _orgRepository.GetAllAsync(cancellationToken);
        var allowedOrgIds = GetAncestorIds(orgs, user.OrganizationId).ToHashSet();

        var allowedRoleIds = new HashSet<Guid>();
        foreach (var orgId in allowedOrgIds)
        {
            var roles = await _roleRepository.GetByOrganizationIdAsync(orgId, cancellationToken);
            foreach (var r in roles)
                allowedRoleIds.Add(r.Id);
        }

        foreach (var roleId in request.RoleIds.Distinct())
        {
            if (!allowedRoleIds.Contains(roleId))
                throw new InvalidOperationException("One or more roles are not allowed for this user organization.");
        }

        user.UpdateDetails(request.Name, request.Email);
        await _userRepository.UpdateAsync(user, cancellationToken);

        await _userRoleRepository.SetUserRolesAsync(user.Id, request.RoleIds, cancellationToken);

        return true;
    }

    private static IReadOnlyList<Guid> GetAncestorIds(IReadOnlyList<UserPermissions.Domain.Entities.Organization> orgs, Guid orgId)
    {
        var byId = orgs.ToDictionary(o => o.Id, o => o.ParentOrganizationId);

        var result = new List<Guid>();
        var current = orgId;

        while (true)
        {
            result.Add(current);

            if (!byId.TryGetValue(current, out var parentId) || parentId is null)
                break;

            current = parentId.Value;
        }

        return result;
    }
}
