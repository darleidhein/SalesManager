using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Queries.Sales.GetSalesByUser;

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
