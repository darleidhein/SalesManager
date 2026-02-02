using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Users.GetUserById;

public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid Id { get; set; }
}
