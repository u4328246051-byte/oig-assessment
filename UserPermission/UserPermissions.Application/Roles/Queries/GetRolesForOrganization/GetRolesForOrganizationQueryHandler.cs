using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Roles.Queries.GetRolesForOrganization;

public sealed class GetRolesForOrganizationQueryHandler
    : IRequestHandler<GetRolesForOrganizationQuery, IReadOnlyList<RoleListItemDto>>
{
    private readonly IRoleRepository _roleRepository;

    public GetRolesForOrganizationQueryHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<IReadOnlyList<RoleListItemDto>> Handle(
        GetRolesForOrganizationQuery request,
        CancellationToken cancellationToken)
    {
        var roles = await _roleRepository.GetByOrganizationIdAsync(
            request.OrganizationId,
            cancellationToken);

        return roles
            .Select(r => new RoleListItemDto
            {
                Id = r.Id,
                Name = r.Name,
                OrganizationId = r.OrganizationId
            })
            .ToList();
    }
}