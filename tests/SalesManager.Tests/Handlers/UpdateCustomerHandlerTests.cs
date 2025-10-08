using AutoMapper;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SalesManager.Api.Commands.Customers;
using SalesManager.Api.Handlers.Customers;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Tests.Handlers;

[TestClass]
public class UpdateCustomerHandlerTests
{
    private Mock<ICustomerRepository> _mockCustomerRepository = null!;
    private Mock<IUnitOfWork> _mockUnitOfWork = null!;
    private Mock<IMapper> _mockMapper = null!;
    private UpdateCustomerHandler _handler = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockCustomerRepository = new Mock<ICustomerRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _handler = new UpdateCustomerHandler(
            _mockCustomerRepository.Object,
            _mockUnitOfWork.Object,
            _mockMapper.Object
        );
    }

    [TestCleanup]
    public void TestCleanup()
    {
        // Limpeza se necessário
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WithValidData_ShouldUpdateCustomer()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand
        {
            Id = customerId,
            Name = "João Silva Atualizado",
            Email = "joao.novo@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Nova, 456",
            City = "São Paulo",
            State = "SP",
            IsActive = true
        };

        var existingCustomer = new Customer
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Antiga, 123"
        };

        var customerDto = new CustomerDto
        {
            Id = customerId,
            Name = command.Name,
            Email = command.Email,
            Phone = command.Phone,
            Address = command.Address
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(existingCustomer);

        _mockCustomerRepository.Setup(x => x.GetByEmailAsync(command.Email))
            .ReturnsAsync((Customer?)null);

        _mockMapper.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>()))
            .Returns(customerDto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(customerId);
        result.Name.Should().Be(command.Name);
        result.Email.Should().Be(command.Email);

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(x => x.UpdateAsync(existingCustomer), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenCustomerNotFound_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync((Customer?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Customer with ID {customerId} not found");

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(x => x.UpdateAsync(It.IsAny<Customer>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenEmailExistsForAnotherCustomer_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var anotherCustomerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        var existingCustomer = new Customer
        {
            Id = customerId,
            Name = "João Silva",
            Email = "old@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Antiga, 123"
        };

        var customerWithSameEmail = new Customer
        {
            Id = anotherCustomerId,
            Name = "Outro Cliente",
            Email = command.Email,
            Phone = "(11) 99999-9999",
            Address = "Rua Outra"
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(existingCustomer);

        _mockCustomerRepository.Setup(x => x.GetByEmailAsync(command.Email))
            .ReturnsAsync(customerWithSameEmail);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Email already exists");

        _mockCustomerRepository.Verify(x => x.UpdateAsync(It.IsAny<Customer>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenEmailBelongsToSameCustomer_ShouldUpdateSuccessfully()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand
        {
            Id = customerId,
            Name = "João Silva Atualizado",
            Email = "joao@example.com", // Mesmo email
            Phone = "(11) 98765-4321",
            Address = "Rua Nova, 456"
        };

        var existingCustomer = new Customer
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Antiga, 123"
        };

        var customerDto = new CustomerDto { Id = customerId, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(existingCustomer);

        _mockCustomerRepository.Setup(x => x.GetByEmailAsync(command.Email))
            .ReturnsAsync(existingCustomer); // Mesmo cliente

        _mockMapper.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>()))
            .Returns(customerDto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        _mockCustomerRepository.Verify(x => x.UpdateAsync(existingCustomer), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_ShouldUpdateAllProperties()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var command = new UpdateCustomerCommand
        {
            Id = customerId,
            Name = "Nome Atualizado",
            Email = "novo@example.com",
            Phone = "(11) 11111-1111",
            Address = "Endereço Atualizado",
            City = "Cidade Nova",
            State = "RJ",
            ZipCode = "99999-999",
            Country = "Brasil",
            IsActive = false
        };

        var existingCustomer = new Customer
        {
            Id = customerId,
            Name = "Nome Antigo",
            Email = "antigo@example.com",
            Phone = "(11) 22222-2222",
            Address = "Endereço Antigo",
            IsActive = true
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(existingCustomer);

        _mockCustomerRepository.Setup(x => x.GetByEmailAsync(command.Email))
            .ReturnsAsync((Customer?)null);

        _mockMapper.Setup(x => x.Map<CustomerDto>(It.IsAny<Customer>()))
            .Returns(new CustomerDto { Id = customerId, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" });

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingCustomer.Name.Should().Be(command.Name);
        existingCustomer.Email.Should().Be(command.Email);
        existingCustomer.Phone.Should().Be(command.Phone);
        existingCustomer.Address.Should().Be(command.Address);
        existingCustomer.City.Should().Be(command.City);
        existingCustomer.State.Should().Be(command.State);
        existingCustomer.ZipCode.Should().Be(command.ZipCode);
        existingCustomer.Country.Should().Be(command.Country);
        existingCustomer.IsActive.Should().BeFalse();
    }
}

