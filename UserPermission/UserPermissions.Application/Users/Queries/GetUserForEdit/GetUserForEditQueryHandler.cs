using MediatR;
using UserPermissions.Application.Common.Interfaces;

namespace UserPermissions.Application.Users.Queries.GetUserForEdit;

public sealed class GetUserForEditQueryHandler
    : IRequestHandler<GetUserForEditQuery, UserForEditDto?>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationRepository _orgRepository;
    private readonly IUserRoleRepository _userRoleRepository;

    public GetUserForEditQueryHandler(
        IUserRepository userRepository,
        IOrganizationRepository orgRepository,
        IUserRoleRepository userRoleRepository)
    {
        _userRepository = userRepository;
        _orgRepository = orgRepository;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<UserForEditDto?> Handle(GetUserForEditQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null) return null;

        var orgs = await _orgRepository.GetAllAsync(cancellationToken);
        var orgName = orgs.FirstOrDefault(o => o.Id == user.OrganizationId)?.Name ?? string.Empty;

        var assignedRoleIds = await _userRoleRepository.GetRoleIdsForUserAsync(user.Id, cancellationToken);

        return new UserForEditDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            OrganizationId = user.OrganizationId,
            OrganizationName = orgName,
            AssignedRoleIds = assignedRoleIds.ToList()
        };
    }
}