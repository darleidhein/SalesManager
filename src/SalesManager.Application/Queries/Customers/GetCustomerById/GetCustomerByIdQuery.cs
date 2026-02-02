using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Customers.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<CustomerDto?>
{
    public Guid Id { get; set; }
}
