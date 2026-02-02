using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Products.GetActiveProducts;

public class GetActiveProductsQuery : IRequest<IEnumerable<ProductDto>>
{
}
