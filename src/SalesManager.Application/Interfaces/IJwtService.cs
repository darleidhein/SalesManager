using SalesManager.Application.DTOs;

namespace SalesManager.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(UserDto user);
    DateTime GetTokenExpiration();
}
