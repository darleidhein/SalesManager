using MediatR;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Sales;

public class GetAllSalesQuery : IRequest<IEnumerable<SaleDto>>
{
    // Empty query - gets all sales
}

public class GetSaleByIdQuery : IRequest<SaleDto?>
{
    public Guid Id { get; set; }
}

public class GetSalesByCustomerQuery : IRequest<IEnumerable<SaleDto>>
{
    public Guid CustomerId { get; set; }
}

public class GetSalesByUserQuery : IRequest<IEnumerable<SaleDto>>
{
    public Guid UserId { get; set; }
}

public class GetSalesByDateRangeQuery : IRequest<IEnumerable<SaleDto>>
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

/// <summary>
/// 🚀 Query otimizada - Usa projection ao invés de Include pesado
/// </summary>
public class GetSalesListOptimizedQuery : IRequest<IEnumerable<SaleListDto>>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}