using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetSaleById;

public class GetSaleByIdQuery : IRequest<SaleDto?>
{
    public Guid Id { get; set; }
}
