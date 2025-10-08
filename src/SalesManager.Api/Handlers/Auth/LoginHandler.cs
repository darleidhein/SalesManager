using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Auth;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Services;

namespace SalesManager.Api.Handlers.Auth;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly JwtService _jwtService;
    private readonly IMapper _mapper;

    public LoginHandler(IUserRepository userRepository, JwtService jwtService, IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);
        
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("User account is disabled");
        }

        var userDto = _mapper.Map<UserDto>(user);
        var token = _jwtService.GenerateToken(userDto);
        var expiresAt = _jwtService.GetTokenExpiration();

        return new AuthResponseDto
        {
            Token = token,
            User = userDto,
            ExpiresAt = expiresAt
        };
    }
}
