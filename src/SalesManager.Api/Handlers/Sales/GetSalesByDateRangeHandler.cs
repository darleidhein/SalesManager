using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Sales;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Sales;

public class GetSalesByDateRangeHandler : IRequestHandler<GetSalesByDateRangeQuery, IEnumerable<SaleDto>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public GetSalesByDateRangeHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SaleDto>> Handle(GetSalesByDateRangeQuery request, CancellationToken cancellationToken)
    {
        var sales = await _saleRepository.GetSalesByDateRangeAsync(request.StartDate, request.EndDate);
        return _mapper.Map<IEnumerable<SaleDto>>(sales);
    }
}
