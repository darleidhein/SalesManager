using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetSalesByDateRange;

public class GetSalesByDateRangeQuery : IRequest<IEnumerable<SaleDto>>
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
