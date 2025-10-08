using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SalesManager.Api.Commands.Customers;
using SalesManager.Api.Validators.Customers;

namespace SalesManager.Tests.Validators;

[TestClass]
public class CreateCustomerCommandValidatorTests
{
    private CreateCustomerCommandValidator _validator = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _validator = new CreateCustomerCommandValidator();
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
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123",
            City = "São Paulo",
            State = "SP",
            ZipCode = "01234-567",
            Country = "Brasil"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenNameIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name" && 
            e.ErrorMessage == "O nome é obrigatório");
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenEmailIsInvalid_ShouldFail()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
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
    [DataRow("(11) 98765-4321", true)]
    [DataRow("11987654321", true)]
    [DataRow("(11) 3456-7890", true)]
    [DataRow("1234", false)]
    [DataRow("abc", false)]
    [DataRow("(00) 98765-4321", false)]
    public void Validate_PhoneFormat_ShouldValidateCorrectly(string phone, bool expectedValid)
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = phone,
            Address = "Rua Exemplo, 123"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        if (expectedValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == "Phone");
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == "Phone");
        }
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenAddressIsEmpty_ShouldFail()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Address");
    }

    [TestMethod]
    [TestCategory("Validators")]
    [DataRow("SP", true)]
    [DataRow("RJ", true)]
    [DataRow("MG", true)]
    [DataRow("S", false)]
    [DataRow("SPP", false)]
    [DataRow("", true)] // Optional field
    public void Validate_StateFormat_ShouldValidateCorrectly(string state, bool expectedValid)
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123",
            State = state
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        if (expectedValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == "State");
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == "State");
        }
    }

    [TestMethod]
    [TestCategory("Validators")]
    [DataRow("01234-567", true)]
    [DataRow("01234567", true)]
    [DataRow("1234", false)]
    [DataRow("abc", false)]
    [DataRow("", true)] // Optional field
    public void Validate_ZipCodeFormat_ShouldValidateCorrectly(string zipCode, bool expectedValid)
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123",
            ZipCode = zipCode
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        if (expectedValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == "ZipCode");
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == "ZipCode");
        }
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_OptionalFields_ShouldAllowNull()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123",
            City = null,
            State = null,
            ZipCode = null,
            Country = null
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Validators")]
    public void Validate_WhenMultipleFieldsInvalid_ShouldReturnAllErrors()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "",
            Email = "email-invalido",
            Phone = "123",
            Address = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThan(2);
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
        result.Errors.Should().Contain(e => e.PropertyName == "Phone");
        result.Errors.Should().Contain(e => e.PropertyName == "Address");
    }
}

