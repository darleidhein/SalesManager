using MediatR;

namespace SalesManager.Application.Commands.Customers.DeleteCustomer;

public class DeleteCustomerCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
