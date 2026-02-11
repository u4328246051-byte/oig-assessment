using MediatR;

namespace OigAssessment.Application.Roles.Queries.GetRolesList;

public record GetRolesListQuery : IRequest<RolesListVm>
{
    public Guid? OrganizationId { get; init; }
    public string? SearchTerm { get; init; }
}

public class RolesListVm
{
    public List<RoleDto> Items { get; set; } = new();
}

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
    public int PermissionCount { get; set; }
    public int UserCount { get; set; }
}
