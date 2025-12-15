using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Organizations.Queries.GetPossibleParents;

public sealed class GetPossibleParentsQueryHandler
    : IRequestHandler<GetPossibleParentsQuery, IReadOnlyList<PossibleParentDto>>
{
    private readonly IOrganizationRepository _orgRepository;

    public GetPossibleParentsQueryHandler(IOrganizationRepository orgRepository)
    {
        _orgRepository = orgRepository;
    }

    public async Task<IReadOnlyList<PossibleParentDto>> Handle(GetPossibleParentsQuery request, CancellationToken cancellationToken)
    {
        var all = await _orgRepository.GetAllAsync(cancellationToken);

        var descendants = GetDescendantIds(all, request.OrganizationId);
        descendants.Add(request.OrganizationId); // exclude self too

        return all
            .Where(o => !descendants.Contains(o.Id))
            .OrderBy(o => o.Name)
            .Select(o => new PossibleParentDto { Id = o.Id, Name = o.Name })
            .ToList();
    }

    private static HashSet<Guid> GetDescendantIds(
        IReadOnlyList<UserPermissions.Domain.Entities.Organization> all,
        Guid rootId)
    {
        var result = new HashSet<Guid>();

        var lookup = all
            .Where(o => o.ParentOrganizationId.HasValue)
            .GroupBy(o => o.ParentOrganizationId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var stack = new Stack<Guid>();
        stack.Push(rootId);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (!lookup.TryGetValue(current, out var children))
                continue;

            foreach (var child in children)
            {
                if (result.Add(child.Id))
                    stack.Push(child.Id);
            }
        }

        return result;
    }
}