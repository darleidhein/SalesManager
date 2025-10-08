using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Sales;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Sales;

public class GetAllSalesHandler : IRequestHandler<GetAllSalesQuery, IEnumerable<SaleDto>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public GetAllSalesHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SaleDto>> Handle(GetAllSalesQuery request, CancellationToken cancellationToken)
    {
        var sales = await _saleRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<SaleDto>>(sales);
    }
}
