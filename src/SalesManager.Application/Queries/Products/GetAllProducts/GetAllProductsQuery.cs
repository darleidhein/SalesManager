using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Products.GetAllProducts;

public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
