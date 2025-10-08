using MediatR;
using SalesManager.Domain.Common;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Products;

public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Sku { get; set; }
    public decimal? MinStockLevel { get; set; }
}

public class GetProductsPagedQuery : IRequest<PagedResult<ProductDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
