using MediatR;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Auth;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
