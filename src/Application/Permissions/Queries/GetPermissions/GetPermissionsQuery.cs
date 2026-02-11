using MediatR;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Permissions.Queries.GetPermissions;

public record GetPermissionsQuery : IRequest<PermissionsListVm>;

public class PermissionsListVm
{
    public List<PermissionDto> Permissions { get; set; } = new();
}

public class PermissionDto
{
    public int Value { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}
