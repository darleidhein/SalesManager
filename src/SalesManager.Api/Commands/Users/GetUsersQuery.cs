using MediatR;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Users;

public class GetAllUsersQuery : IRequest<IEnumerable<UserDto>>
{
    // Empty query - gets all users
}

public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid Id { get; set; }
}

public class GetUserByUsernameQuery : IRequest<UserDto?>
{
    public string Username { get; set; } = string.Empty;
}
