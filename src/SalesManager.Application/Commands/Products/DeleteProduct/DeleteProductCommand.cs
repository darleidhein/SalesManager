using MediatR;

namespace SalesManager.Application.Commands.Products.DeleteProduct;

public class DeleteProductCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
