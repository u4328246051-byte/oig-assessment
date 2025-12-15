using MediatR;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Domain.Entities;

namespace UserPermissions.Application.Users.Queries.GetUsersForOrganizationTree;

public sealed class GetUsersForOrganizationTreeQueryHandler
    : IRequestHandler<GetUsersForOrganizationTreeQuery, IReadOnlyList<UserListItemDto>>
{
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IUserRepository _userRepository;

    public GetUsersForOrganizationTreeQueryHandler(
        IOrganizationRepository organizationRepository,
        IUserRepository userRepository)
    {
        _organizationRepository = organizationRepository;
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyList<UserListItemDto>> Handle(
        GetUsersForOrganizationTreeQuery request,
        CancellationToken cancellationToken)
    {
        var organizations = await _organizationRepository.GetAllAsync(cancellationToken);

        var orgIds = GetDescendantIds(organizations, request.OrganizationId);

        var users = await _userRepository.GetByOrganizationIdsAsync(orgIds, cancellationToken);

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLowerInvariant();
            users = users
                .Where(u => u.Name.ToLowerInvariant().Contains(term))
                .ToList();
        }

        var orgLookup = organizations.ToDictionary(o => o.Id, o => o.Name);

        return users
            .Select(u => new UserListItemDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                OrganizationId = u.OrganizationId,
                OrganizationName = orgLookup.TryGetValue(u.OrganizationId, out var name)
                    ? name
                    : string.Empty
            })
            .ToList();
    }

    private static IReadOnlyList<Guid> GetDescendantIds(
        IReadOnlyList<Organization> allOrganizations,
        Guid rootOrgId)
    {
        var result = new List<Guid> { rootOrgId };

        // Only take organizations that actually have a parent
        var lookup = allOrganizations
            .Where(o => o.ParentOrganizationId.HasValue)
            .GroupBy(o => o.ParentOrganizationId.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var stack = new Stack<Guid>();
        stack.Push(rootOrgId);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (!lookup.TryGetValue(current, out var children))
                continue;

            foreach (var child in children)
            {
                result.Add(child.Id);
                stack.Push(child.Id);
            }
        }

        return result;
    }
}
