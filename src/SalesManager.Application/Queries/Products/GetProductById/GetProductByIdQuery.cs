using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Queries.Products.GetProductById;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }
}
