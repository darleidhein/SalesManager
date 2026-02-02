using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Queries.Sales.GetSalesListOptimized;

public class GetSalesListOptimizedHandler : IRequestHandler<GetSalesListOptimizedQuery, IEnumerable<SaleListDto>>
{
    private readonly ISaleRepository _saleRepository;

    public GetSalesListOptimizedHandler(ISaleRepository saleRepository)
    {
        _saleRepository = saleRepository;
    }

    public async Task<IEnumerable<SaleListDto>> Handle(GetSalesListOptimizedQuery request, CancellationToken cancellationToken)
    {
        return await _saleRepository.GetSalesListOptimizedAsync(request.StartDate, request.EndDate);
    }
}
