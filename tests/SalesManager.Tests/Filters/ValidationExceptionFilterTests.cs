using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SalesManager.Api.Filters;

namespace SalesManager.Tests.Filters;

[TestClass]
public class ValidationExceptionFilterTests
{
    private Mock<ILogger<ValidationExceptionFilter>> _mockLogger = null!;
    private ValidationExceptionFilter _filter = null!;
    private ExceptionContext _exceptionContext = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockLogger = new Mock<ILogger<ValidationExceptionFilter>>();
        _filter = new ValidationExceptionFilter(_mockLogger.Object);

        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ActionDescriptor()
        );

        _exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>());
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Limpeza se necessário
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_WithValidationException_ShouldSetUnprocessableEntityResult()
    {
        // Arrange
        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "O nome é obrigatório"),
            new ValidationFailure("Email", "O e-mail deve ser válido")
        };

        var validationException = new ValidationException(validationFailures);
        _exceptionContext.Exception = validationException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        _exceptionContext.Result.Should().NotBeNull();
        _exceptionContext.Result.Should().BeOfType<UnprocessableEntityObjectResult>();
        
        var result = _exceptionContext.Result as UnprocessableEntityObjectResult;
        result!.Value.Should().BeOfType<ValidationProblemDetails>();
        
        var problemDetails = result.Value as ValidationProblemDetails;
        problemDetails!.Status.Should().Be(422);
        problemDetails.Title.Should().Be("Erro de Validação");
        problemDetails.Errors.Should().ContainKey("Name");
        problemDetails.Errors.Should().ContainKey("Email");
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_WithValidationException_ShouldMarkExceptionAsHandled()
    {
        // Arrange
        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Field", "Error message")
        };

        var validationException = new ValidationException(validationFailures);
        _exceptionContext.Exception = validationException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        _exceptionContext.ExceptionHandled.Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_WithNonValidationException_ShouldNotHandleException()
    {
        // Arrange
        var genericException = new InvalidOperationException("Some error");
        _exceptionContext.Exception = genericException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        _exceptionContext.ExceptionHandled.Should().BeFalse();
        _exceptionContext.Result.Should().BeNull();
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_WithMultipleErrorsOnSameField_ShouldGroupErrorsCorrectly()
    {
        // Arrange
        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Password", "A senha é obrigatória"),
            new ValidationFailure("Password", "A senha deve ter pelo menos 6 caracteres"),
            new ValidationFailure("Username", "O nome de usuário é obrigatório")
        };

        var validationException = new ValidationException(validationFailures);
        _exceptionContext.Exception = validationException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        var result = _exceptionContext.Result as UnprocessableEntityObjectResult;
        var problemDetails = result!.Value as ValidationProblemDetails;
        
        problemDetails!.Errors["Password"].Should().HaveCount(2);
        problemDetails.Errors["Username"].Should().ContainSingle();
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_ShouldLogWarning()
    {
        // Arrange
        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Field", "Error message")
        };

        var validationException = new ValidationException(validationFailures);
        _exceptionContext.Exception = validationException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [TestMethod]
    [TestCategory("Filters")]
    public void OnException_ShouldSetCorrectProblemDetailsProperties()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/customers";
        
        var actionContext = new ActionContext(
            httpContext,
            new RouteData(),
            new ActionDescriptor()
        );

        _exceptionContext = new ExceptionContext(actionContext, new List<IFilterMetadata>());

        var validationFailures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "Nome é obrigatório")
        };

        var validationException = new ValidationException(validationFailures);
        _exceptionContext.Exception = validationException;

        // Act
        _filter.OnException(_exceptionContext);

        // Assert
        var result = _exceptionContext.Result as UnprocessableEntityObjectResult;
        var problemDetails = result!.Value as ValidationProblemDetails;
        
        problemDetails!.Status.Should().Be(422);
        problemDetails.Title.Should().Be("Erro de Validação");
        problemDetails.Detail.Should().Be("Um ou mais campos estão inválidos. Verifique os erros abaixo.");
        problemDetails.Instance.Should().Be("/api/customers");
    }
}

