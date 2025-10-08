using MediatR;

namespace SalesManager.Api.Commands.Customers;

public class DeleteCustomerCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

