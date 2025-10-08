using AutoMapper;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SalesManager.Api.Commands.Auth;
using SalesManager.Api.Handlers.Auth;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Services;

namespace SalesManager.Tests.Handlers;

[TestClass]
public class LoginHandlerTests
{
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<JwtService> _mockJwtService = null!;
    private Mock<IMapper> _mockMapper = null!;
    private LoginHandler _handler = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockJwtService = new Mock<JwtService>(MockBehavior.Loose, null!);
        _mockMapper = new Mock<IMapper>();
        _handler = new LoginHandler(_mockUserRepository.Object, _mockJwtService.Object, _mockMapper.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Limpeza se necessário
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WithValidCredentials_ShouldReturnAuthResponse()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = "password123"
        };

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = passwordHash,
            Email = "admin@example.com",
            FullName = "Admin User",
            Role = "Admin",
            IsActive = true
        };

        var userDto = new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role
        };

        var expectedToken = "jwt-token-12345";
        var expectedExpiration = DateTime.UtcNow.AddHours(1);

        _mockUserRepository.Setup(x => x.GetByUsernameAsync(command.Username))
            .ReturnsAsync(user);
        
        _mockMapper.Setup(x => x.Map<UserDto>(user))
            .Returns(userDto);
        
        _mockJwtService.Setup(x => x.GenerateToken(userDto))
            .Returns(expectedToken);
        
        _mockJwtService.Setup(x => x.GetTokenExpiration())
            .Returns(expectedExpiration);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.User.Should().BeEquivalentTo(userDto);
        result.ExpiresAt.Should().Be(expectedExpiration);
        
        _mockUserRepository.Verify(x => x.GetByUsernameAsync(command.Username), Times.Once);
        _mockJwtService.Verify(x => x.GenerateToken(userDto), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WithInvalidUsername_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "nonexistent",
            Password = "password123"
        };

        _mockUserRepository.Setup(x => x.GetByUsernameAsync(command.Username))
            .ReturnsAsync((User?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid username or password");
        
        _mockUserRepository.Verify(x => x.GetByUsernameAsync(command.Username), Times.Once);
        _mockJwtService.Verify(x => x.GenerateToken(It.IsAny<UserDto>()), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WithInvalidPassword_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = "wrongpassword"
        };

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = passwordHash,
            Email = "admin@example.com",
            FullName = "Admin User",
            Role = "Admin",
            IsActive = true
        };

        _mockUserRepository.Setup(x => x.GetByUsernameAsync(command.Username))
            .ReturnsAsync(user);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid username or password");
        
        _mockUserRepository.Verify(x => x.GetByUsernameAsync(command.Username), Times.Once);
        _mockJwtService.Verify(x => x.GenerateToken(It.IsAny<UserDto>()), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WithInactiveUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = "password123"
        };

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            PasswordHash = passwordHash,
            Email = "admin@example.com",
            FullName = "Admin User",
            Role = "Admin",
            IsActive = false // Usuario inativo
        };

        _mockUserRepository.Setup(x => x.GetByUsernameAsync(command.Username))
            .ReturnsAsync(user);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User account is disabled");
        
        _mockUserRepository.Verify(x => x.GetByUsernameAsync(command.Username), Times.Once);
        _mockJwtService.Verify(x => x.GenerateToken(It.IsAny<UserDto>()), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_ShouldMapUserCorrectly()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "testuser",
            Password = "password123"
        };

        var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            PasswordHash = passwordHash,
            Email = "test@example.com",
            FullName = "Test User",
            Role = "Seller",
            IsActive = true
        };

        var userDto = new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role
        };

        _mockUserRepository.Setup(x => x.GetByUsernameAsync(command.Username))
            .ReturnsAsync(user);
        
        _mockMapper.Setup(x => x.Map<UserDto>(user))
            .Returns(userDto);
        
        _mockJwtService.Setup(x => x.GenerateToken(userDto))
            .Returns("token");
        
        _mockJwtService.Setup(x => x.GetTokenExpiration())
            .Returns(DateTime.UtcNow.AddHours(1));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockMapper.Verify(x => x.Map<UserDto>(user), Times.Once);
        result.User.Should().BeEquivalentTo(userDto);
    }
}

