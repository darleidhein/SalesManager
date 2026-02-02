using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetAllSales;

public class GetAllSalesQuery : IRequest<IEnumerable<SaleDto>>
{
}
