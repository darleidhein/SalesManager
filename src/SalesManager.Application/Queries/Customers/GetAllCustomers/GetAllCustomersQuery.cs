using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Customers.GetAllCustomers;

public class GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>
{
    // Empty query - gets all customers
}
