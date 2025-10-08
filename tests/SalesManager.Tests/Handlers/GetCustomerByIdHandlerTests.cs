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
public class GetCustomerByIdHandlerTests
{
    private Mock<ICustomerRepository> _mockCustomerRepository = null!;
    private Mock<IMapper> _mockMapper = null!;
    private GetCustomerByIdHandler _handler = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockCustomerRepository = new Mock<ICustomerRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetCustomerByIdHandler(
            _mockCustomerRepository.Object,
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
    public async Task Handle_WhenCustomerExists_ShouldReturnCustomerDto()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var query = new GetCustomerByIdQuery { Id = customerId };

        var customer = new Customer
        {
            Id = customerId,
            Name = "João Silva",
            Email = "joao@example.com",
            Phone = "(11) 98765-4321",
            Address = "Rua Exemplo, 123"
        };

        var customerDto = new CustomerDto
        {
            Id = customerId,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);

        _mockMapper.Setup(x => x.Map<CustomerDto>(customer))
            .Returns(customerDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(customerId);
        result.Name.Should().Be(customer.Name);
        result.Email.Should().Be(customer.Email);

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockMapper.Verify(x => x.Map<CustomerDto>(customer), Times.Once);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_WhenCustomerNotFound_ShouldReturnNull()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var query = new GetCustomerByIdQuery { Id = customerId };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync((Customer?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        _mockCustomerRepository.Verify(x => x.GetByIdAsync(customerId), Times.Once);
        _mockMapper.Verify(x => x.Map<CustomerDto>(It.IsAny<Customer>()), Times.Never);
    }

    [TestMethod]
    [TestCategory("Handlers")]
    public async Task Handle_ShouldMapCustomerToDto()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var query = new GetCustomerByIdQuery { Id = customerId };
        var customer = new Customer { Id = customerId, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };
        var customerDto = new CustomerDto { Id = customerId, Name = "Test", Email = "test@test.com", Phone = "123", Address = "Test" };

        _mockCustomerRepository.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);

        _mockMapper.Setup(x => x.Map<CustomerDto>(customer))
            .Returns(customerDto);

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mockMapper.Verify(x => x.Map<CustomerDto>(customer), Times.Once);
    }
}

