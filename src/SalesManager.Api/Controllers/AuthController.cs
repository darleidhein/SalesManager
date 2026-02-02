using MediatR;
using Microsoft.AspNetCore.Mvc;
using SalesManager.Application.Commands.Auth.Login;
using SalesManager.Application.DTOs;

namespace SalesManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Realiza o login do usuário
    /// </summary>
    /// <param name="loginDto">Credenciais de login</param>
    /// <returns>Token JWT de autenticação</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        var command = new LoginCommand 
        { 
            Username = loginDto.Username, 
            Password = loginDto.Password 
        };
        var response = await _mediator.Send(command);
        return Ok(response);
    }

}
