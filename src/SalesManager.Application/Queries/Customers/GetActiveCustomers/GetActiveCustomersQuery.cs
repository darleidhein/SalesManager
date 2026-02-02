using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Customers.GetActiveCustomers;

public class GetActiveCustomersQuery : IRequest<IEnumerable<CustomerDto>>
{
    // Empty query - gets active customers only
}
