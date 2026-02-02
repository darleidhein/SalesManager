using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Commands.Users.CreateUser;

public class CreateUserCommand : IRequest<UserDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Seller";
}
