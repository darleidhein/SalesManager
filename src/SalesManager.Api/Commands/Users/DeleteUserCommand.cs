using MediatR;

namespace SalesManager.Api.Commands.Users;

public class DeleteUserCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

