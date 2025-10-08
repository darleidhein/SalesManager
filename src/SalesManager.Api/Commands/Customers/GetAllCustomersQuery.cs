using MediatR;
using SalesManager.Domain.Common;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Customers;

public class GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>
{
    // Empty query - gets all customers
}

public class GetCustomersPagedQuery : IRequest<PagedResult<CustomerDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class GetActiveCustomersQuery : IRequest<IEnumerable<CustomerDto>>
{
    // Empty query - gets active customers only
}

public class GetCustomerByIdQuery : IRequest<CustomerDto?>
{
    public Guid Id { get; set; }
}
