using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Sales.GetSalesByUser;

public class GetSalesByUserQuery : IRequest<IEnumerable<SaleDto>>
{
    public Guid UserId { get; set; }
}
