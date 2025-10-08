using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SalesManager.Api.Commands.Auth;
using SalesManager.Api.Validators.Auth;

namespace SalesManager.Tests.Validators;

[TestClass]
public class LoginCommandValidatorTests
{
    private LoginCommandValidator _validator = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _validator = new LoginCommandValidator();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Limpeza se necessário
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenAllFieldsAreValid_ShouldPass()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenUsernameIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "",
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Username");
        result.Errors.First(e => e.PropertyName == "Username").ErrorMessage
            .Should().Be("O nome de usuário é obrigatório");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenUsernameTooShort_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "ab",
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Username");
        result.Errors.First().ErrorMessage
            .Should().Be("O nome de usuário deve ter pelo menos 3 caracteres");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenUsernameTooLong_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = new string('a', 51), // 51 caracteres
            Password = "password123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Username");
        result.Errors.First().ErrorMessage
            .Should().Be("O nome de usuário deve ter no máximo 50 caracteres");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenPasswordIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Password");
        result.Errors.First().ErrorMessage
            .Should().Be("A senha é obrigatória");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenPasswordTooShort_ShouldFail()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "admin",
            Password = "12"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Password");
        result.Errors.First().ErrorMessage
            .Should().Be("A senha deve ter pelo menos 3 caracteres");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenMultipleFieldsInvalid_ShouldReturnAllErrors()
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = "",
            Password = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [TestMethod]
    [TestCategory("Validators")]
    [DataRow("abc", "123456", true)]
    [DataRow("user123", "mypassword", true)]
    [DataRow("admin", "pass123", true)]
    [DataRow("a", "123456", false)]
    [DataRow("ab", "123456", false)]
    [DataRow("abc", "12", false)]
    [DataRow("abc", "12345", false)]
    public void Validate_WithVariousInputs_ShouldValidateCorrectly(string username, string password, bool expectedValid)
    {
        // Arrange
        var command = new LoginCommand
        {
            Username = username,
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().Be(expectedValid);
    }
}

