using MediatR;
using SalesManager.Domain.DTOs;

namespace SalesManager.Api.Commands.Products;

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
    // Empty query - gets all products
}

public class GetActiveProductsQuery : IRequest<IEnumerable<ProductDto>>
{
    // Empty query - gets active products only
}

public class GetLowStockProductsQuery : IRequest<IEnumerable<ProductDto>>
{
    // Empty query - gets low stock products
}

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }
}

/// <summary>
/// 🗄️ Query com cache - 99% mais rápido em chamadas subsequentes
/// </summary>
public class GetProductCategoriesQuery : IRequest<IEnumerable<string>>
{
    // Empty query - gets all categories with cache
}