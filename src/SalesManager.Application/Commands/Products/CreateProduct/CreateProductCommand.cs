using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Commands.Products.CreateProduct;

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
