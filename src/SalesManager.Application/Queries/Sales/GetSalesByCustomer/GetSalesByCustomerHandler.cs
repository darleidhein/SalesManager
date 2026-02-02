using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Queries.Sales.GetSalesByCustomer;

public class GetSalesByCustomerHandler : IRequestHandler<GetSalesByCustomerQuery, IEnumerable<SaleDto>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public GetSalesByCustomerHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SaleDto>> Handle(GetSalesByCustomerQuery request, CancellationToken cancellationToken)
    {
        var sales = await _saleRepository.GetSalesByCustomerAsync(request.CustomerId);
        return _mapper.Map<IEnumerable<SaleDto>>(sales);
    }
}
