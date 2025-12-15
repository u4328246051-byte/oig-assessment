using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Users.Queries.GetAvailableRolesForUser;

public sealed class GetAvailableRolesForUserQueryHandler
    : IRequestHandler<GetAvailableRolesForUserQuery, IReadOnlyList<AvailableRoleDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationRepository _orgRepository;
    private readonly IRoleRepository _roleRepository;

    public GetAvailableRolesForUserQueryHandler(
        IUserRepository userRepository,
        IOrganizationRepository orgRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _orgRepository = orgRepository;
        _roleRepository = roleRepository;
    }

    public async Task<IReadOnlyList<AvailableRoleDto>> Handle(GetAvailableRolesForUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null) return Array.Empty<AvailableRoleDto>();

        var orgs = await _orgRepository.GetAllAsync(cancellationToken);
        var allowedOrgIds = GetAncestorIds(orgs, user.OrganizationId);

        // roles from user org + ancestors
        var roles = new List<UserPermissions.Domain.Entities.Role>();
        foreach (var orgId in allowedOrgIds)
        {
            var r = await _roleRepository.GetByOrganizationIdAsync(orgId, cancellationToken);
            roles.AddRange(r);
        }

        var orgLookup = orgs.ToDictionary(o => o.Id, o => o.Name);

        return roles
            .OrderBy(r => r.Name)
            .Select(r => new AvailableRoleDto
            {
                Id = r.Id,
                Name = r.Name,
                OrganizationId = r.OrganizationId,
                OrganizationName = orgLookup.TryGetValue(r.OrganizationId, out var name) ? name : ""
            })
            .ToList();
    }

    private static IReadOnlyList<Guid> GetAncestorIds(IReadOnlyList<UserPermissions.Domain.Entities.Organization> orgs, Guid orgId)
    {
        // orgId + parents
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
