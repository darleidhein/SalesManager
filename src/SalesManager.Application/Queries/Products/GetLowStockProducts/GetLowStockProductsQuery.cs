using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Products.GetLowStockProducts;

public class GetLowStockProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
