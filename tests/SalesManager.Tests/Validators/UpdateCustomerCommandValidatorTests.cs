using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SalesManager.Api.Commands.Customers;
using SalesManager.Api.Validators.Customers;

namespace SalesManager.Tests.Validators;

[TestClass]
public class UpdateCustomerCommandValidatorTests
{
    private UpdateCustomerCommandValidator _validator = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _validator = new UpdateCustomerCommandValidator();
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
        var command = new UpdateCustomerCommand
        {
            Id = Guid.NewGuid(),
            Name = "João Silva Atualizado",
            Email = "joao.novo@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Nova, 456",
            City = "São Paulo",
            State = "SP",
            ZipCode = "01234-567",
            Country = "Brasil",
            IsActive = true
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenIdIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new UpdateCustomerCommand
        {
            Id = Guid.Empty,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Id" && 
            e.ErrorMessage == "O ID é obrigatório");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenNameIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new UpdateCustomerCommand
        {
            Id = Guid.NewGuid(),
            Name = "",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenEmailIsInvalid_ShouldFail()
    {
        // Arrange
        var command = new UpdateCustomerCommand
        {
            Id = Guid.NewGuid(),
            Name = "João Silva",
            Email = "email-invalido",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email" && 
            e.ErrorMessage == "O e-mail deve ser válido");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenMultipleFieldsInvalid_ShouldReturnAllErrors()
    {
        // Arrange
        var command = new UpdateCustomerCommand
        {
            Id = Guid.Empty,
            Name = "",
            Email = "invalid-email",
            Phone = "123",
            Address = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThan(3);
        result.Errors.Should().Contain(e => e.PropertyName == "Id");
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenOptionalFieldsAreNull_ShouldPass()
    {
        // Arrange
        var command = new UpdateCustomerCommand
        {
            Id = Guid.NewGuid(),
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123",
            City = null,
            State = null,
            ZipCode = null,
            Country = null,
            IsActive = true
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}

