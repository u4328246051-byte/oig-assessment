using MediatR;

namespace OigAssessment.Application.Roles.Queries.GetAvailableRoles;

public record GetAvailableRolesQuery(Guid OrganizationId) : IRequest<AvailableRolesVm>;

public class AvailableRolesVm
{
    public List<AvailableRoleDto> Items { get; set; } = new();
}

public class AvailableRoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
    public int Level { get; set; }
}
