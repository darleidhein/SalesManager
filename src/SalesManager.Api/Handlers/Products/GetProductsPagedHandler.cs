using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Products;
using SalesManager.Domain.Common;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Products;

public class GetProductsPagedHandler : IRequestHandler<GetProductsPagedQuery, PagedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsPagedHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> Handle(GetProductsPagedQuery request, CancellationToken cancellationToken)
    {
        var pagedProducts = await _productRepository.GetPagedAsync(request.Page, request.PageSize);
        
        var productDtos = _mapper.Map<IEnumerable<ProductDto>>(pagedProducts.Items);
        
        return new PagedResult<ProductDto>(
            productDtos,
            pagedProducts.TotalCount,
            pagedProducts.CurrentPage,
            pagedProducts.PageSize
        );
    }
}

