using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SalesManager.Api.Commands.Customers;
using SalesManager.Api.Handlers.Customers;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Tests.Handlers;

[TestClass]
public class DeleteCustomerHandlerTests
{
    private Mock<ICustomerRepository> _mockCustomerRepository = null!;
    private Mock<IUnitOfWork> _mockUnitOfWork = null!;
    private DeleteCustomerHandler _handler = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockCustomerRepository = new Mock<ICustomerRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new DeleteCustomerHandler(
            _mockCustomerRepository.Object,
            _mockUnitOfWork.Object
        );
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Limpeza se necessário
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenCustomerExists_ShouldDeleteCustomer()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new DeleteCustomerCommand { Id = customerId };

        var customer = new Customer
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);

        _mockCustomerRepository.Setup(x => x.DeleteAsync(customerId))
            .Returns(Task.CompletedTask);

        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(x => x.DeleteAsync(customerId), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenCustomerNotFound_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new DeleteCustomerCommand { Id = customerId };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync((Customer?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Customer with ID {customerId} not found");

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(x => x.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_ShouldCallRepositoryInCorrectOrder()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new DeleteCustomerCommand { Id = customerId };
        var customer = new Customer { Id = customerId, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };

        var callOrder = new List<string>();

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer)
            .Callback(() => callOrder.Add("GetByIdAsync"));

        _mockCustomerRepository.Setup(x => x.DeleteAsync(customerId))
            .Returns(Task.CompletedTask)
            .Callback(() => callOrder.Add("DeleteAsync"));

        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1)
            .Callback(() => callOrder.Add("SaveChangesAsync"));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        callOrder.Should().ContainInOrder("GetByIdAsync", "DeleteAsync", "SaveChangesAsync");
    }
}

