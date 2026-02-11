using MediatR;

namespace OigAssessment.Application.Users.Commands.DeleteUser;

public record DeleteUserCommand(Guid Id) : IRequest<Unit>;
