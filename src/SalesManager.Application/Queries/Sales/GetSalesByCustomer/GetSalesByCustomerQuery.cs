using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetSalesByCustomer;

public class GetSalesByCustomerQuery : IRequest<IEnumerable<SaleDto>>
{
    public Guid CustomerId { get; set; }
}
