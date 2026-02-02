using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Users.GetUserByUsername;

public class GetUserByUsernameQuery : IRequest<UserDto?>
{
    public string Username { get; set; } = string.Empty;
}
