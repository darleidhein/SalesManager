using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Sales;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Sales;

public class GetSalesByUserHandler : IRequestHandler<GetSalesByUserQuery, IEnumerable<SaleDto>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public GetSalesByUserHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SaleDto>> Handle(GetSalesByUserQuery request, CancellationToken cancellationToken)
    {
        var sales = await _saleRepository.GetSalesByUserAsync(request.UserId);
        return _mapper.Map<IEnumerable<SaleDto>>(sales);
    }
}
