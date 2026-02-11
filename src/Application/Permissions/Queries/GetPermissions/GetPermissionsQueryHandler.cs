using MediatR;
using OigAssessment.Domain.Enums;

namespace OigAssessment.Application.Permissions.Queries.GetPermissions;

public class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, PermissionsListVm>
{
    public Task<PermissionsListVm> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = Enum.GetValues<Permission>()
            .Select(p => new PermissionDto
            {
                Value = (int)p,
                Name = p.ToString(),
                Category = GetCategory(p)
            })
            .ToList();
        
        return Task.FromResult(new PermissionsListVm { Permissions = permissions });
    }
    
    private static string GetCategory(Permission p)
    {
        return (int)p switch
        {
            >= 1 and <= 9 => "User Management",
            >= 10 and <= 19 => "Role Management",
            >= 20 and <= 29 => "Organization Management",
            _ => "Other"
        };
    }
}
