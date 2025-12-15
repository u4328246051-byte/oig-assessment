using MediatR;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Domain.Entities;

namespace UserPermissions.Application.Organizations.Queries.GetOrganizationTree;

public sealed class GetOrganizationTreeQueryHandler
    : IRequestHandler<GetOrganizationTreeQuery, IReadOnlyList<OrganizationTreeNodeDto>>
{
    private readonly IOrganizationRepository _organizationRepository;

    public GetOrganizationTreeQueryHandler(IOrganizationRepository organizationRepository)
    {
        _organizationRepository = organizationRepository;
    }

    public async Task<IReadOnlyList<OrganizationTreeNodeDto>> Handle(
        GetOrganizationTreeQuery request,
        CancellationToken cancellationToken)
    {
        var organizations = await _organizationRepository.GetAllAsync(cancellationToken);

        // Build a dictionary for quick lookup
        var lookup = organizations.ToDictionary(o => o.Id);

        // Create DTOs
        var dtoLookup = organizations.ToDictionary(
            o => o.Id,
            o => new OrganizationTreeNodeDto
            {
                Id = o.Id,
                Name = o.Name,
                ParentOrganizationId = o.ParentOrganizationId
            });

        // Build the tree (link children)
        List<OrganizationTreeNodeDto> roots = new();

        foreach (var org in organizations)
        {
            var dto = dtoLookup[org.Id];

            if (org.ParentOrganizationId is null)
            {
                roots.Add(dto);
            }
            else if (dtoLookup.TryGetValue(org.ParentOrganizationId.Value, out var parentDto))
            {
                parentDto.Children.Add(dto);
            }
        }

        return roots;
    }
}