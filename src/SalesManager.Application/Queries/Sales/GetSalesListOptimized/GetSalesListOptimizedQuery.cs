using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetSalesListOptimized;

public class GetSalesListOptimizedQuery : IRequest<IEnumerable<SaleListDto>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
