using MediatR;

namespace OigAssessment.Application.Organizations.Queries.GetOrganizationHierarchy;

public record GetOrganizationHierarchyQuery : IRequest<OrganizationNodeDto>
{
    public Guid? RootId { get; init; }
}

public class OrganizationNodeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public int Level { get; set; }
    public int UserCount { get; set; }
    public int RoleCount { get; set; }
    public List<OrganizationNodeDto> Children { get; set; } = new();
}
