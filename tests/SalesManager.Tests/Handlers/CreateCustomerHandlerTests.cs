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
public class CreateCustomerHandlerTests
{
    private Mock<ICustomerRepository> _mockCustomerRepository = null!;
    private Mock<IUnitOfWork> _mockUnitOfWork = null!;
    private Mock<IMapper> _mockMapper = null!;
    private CreateCustomerHandler _handler = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockCustomerRepository = new Mock<ICustomerRepository>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockMapper = new Mock<IMapper>();
        _handler = new CreateCustomerHandler(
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
    public async Task Handle_WithValidData_ShouldCreateCustomer()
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
            ZipCode = "01234-567"
        };

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Email = command.Email,
            Phone = command.Phone,
            Address = command.Address,
            City = command.City,
            State = command.State,
            ZipCode = command.ZipCode
        };

        var customerDto = new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        };

        _mockCustomerRepository.Setup(x => x.EmailExistsAsync(command.Email))
            .ReturnsAsync(false);

        _mockMapper.Setup(x => x.Map<Customer>(command))
            .Returns(customer);

        _mockMapper.Setup(x => x.Map<CustomerDto>(customer))
            .Returns(customerDto);

        _mockCustomerRepository.Setup(x => x.AddAsync(It.IsAny<Customer>()))
            .ReturnsAsync(customer);

        _mockUnitOfWork.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be(command.Email);
        result.Name.Should().Be(command.Name);

        _mockCustomerRepository.Verify(x => x.EmailExistsAsync(command.Email), Times.Once);
        _mockCustomerRepository.Verify(x => x.AddAsync(It.IsAny<Customer>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenEmailAlreadyExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        _mockCustomerRepository.Setup(x => x.EmailExistsAsync(command.Email))
            .ReturnsAsync(true);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Email already exists");

        _mockCustomerRepository.Verify(x => x.EmailExistsAsync(command.Email), Times.Once);
        _mockCustomerRepository.Verify(x => x.AddAsync(It.IsAny<Customer>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_ShouldMapCommandToEntity()
    {
        // Arrange
        var command = new CreateCustomerCommand
        {
            Name = "Maria Santos",
            Email = "maria@example.com",
            Phone = "(21) 99999-8888",
            Address = "Av. Brasil, 1000"
        };

        var customer = new Customer { Id = Guid.NewGuid(), Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };
        var customerDto = new CustomerDto { Id = customer.Id, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };

        _mockCustomerRepository.Setup(x => x.EmailExistsAsync(command.Email))
            .ReturnsAsync(false);

        _mockMapper.Setup(x => x.Map<Customer>(command))
            .Returns(customer);

        _mockMapper.Setup(x => x.Map<CustomerDto>(customer))
            .Returns(customerDto);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _mockMapper.Verify(x => x.Map<Customer>(command), Times.Once);
        _mockMapper.Verify(x => x.Map<CustomerDto>(customer), Times.Once);
    }
}

