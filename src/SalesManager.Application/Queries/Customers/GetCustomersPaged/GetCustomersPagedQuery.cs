using MediatR;
using SalesManager.Application.Common;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Customers.GetCustomersPaged;

public class GetCustomersPagedQuery : IRequest<PagedResult<CustomerDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
