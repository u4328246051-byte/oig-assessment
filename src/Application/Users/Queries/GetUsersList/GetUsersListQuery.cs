using MediatR;

namespace OigAssessment.Application.Users.Queries.GetUsersList;

public record GetUsersListQuery : IRequest<UsersListVm>
{
    public Guid? OrganizationId { get; init; }
    public string? SearchTerm { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
