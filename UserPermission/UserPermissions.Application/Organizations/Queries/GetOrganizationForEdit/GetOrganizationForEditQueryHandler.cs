using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Organizations.Queries.GetOrganizationForEdit;

public sealed class GetOrganizationForEditQueryHandler
    : IRequestHandler<GetOrganizationForEditQuery, OrganizationForEditDto?>
{
    private readonly IOrganizationRepository _orgRepository;

    public GetOrganizationForEditQueryHandler(IOrganizationRepository orgRepository)
    {
        _orgRepository = orgRepository;
    }

    public async Task<OrganizationForEditDto?> Handle(GetOrganizationForEditQuery request, CancellationToken cancellationToken)
    {
        var org = await _orgRepository.GetByIdAsync(request.OrganizationId, cancellationToken);
        if (org is null) return null;

        return new OrganizationForEditDto
        {
            Id = org.Id,
            Name = org.Name,
            ParentOrganizationId = org.ParentOrganizationId
        };
    }
}