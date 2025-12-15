using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Organizations.Commands.UpdateOrganization;

public sealed class UpdateOrganizationCommandHandler : IRequestHandler<UpdateOrganizationCommand, bool>
{
    private readonly IOrganizationRepository _orgRepository;

    public UpdateOrganizationCommandHandler(IOrganizationRepository orgRepository)
    {
        _orgRepository = orgRepository;
    }

    public async Task<bool> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Organization name is required.");

        var org = await _orgRepository.GetByIdAsync(request.OrganizationId, cancellationToken);
        if (org is null) return false;

        var all = await _orgRepository.GetAllAsync(cancellationToken);

        // validate new parent exists (if not null)
        if (request.ParentOrganizationId is not null &&
            all.All(x => x.Id != request.ParentOrganizationId.Value))
        {
            throw new InvalidOperationException("Parent organization does not exist.");
        }

        // cycle prevention:
        // cannot set parent to self or to any descendant
        if (request.ParentOrganizationId == request.OrganizationId)
            throw new InvalidOperationException("Organization cannot be parent of itself.");

        var descendants = GetDescendantIds(all, request.OrganizationId);
        if (request.ParentOrganizationId is not null && descendants.Contains(request.ParentOrganizationId.Value))
            throw new InvalidOperationException("Cannot move organization under its descendant (cycle).");

        org.Rename(request.Name);
        org.ChangeParent(request.ParentOrganizationId);

        await _orgRepository.UpdateAsync(org, cancellationToken);
        return true;
    }

    private static HashSet<Guid> GetDescendantIds(
        IReadOnlyList<UserPermissions.Domain.Entities.Organization> all,
        Guid rootId)
    {
        var result = new HashSet<Guid>();

        // IMPORTANT: group key can be null => handle separately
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
