using MediatR;

namespace SalesManager.Api.Commands.Products;

public class DeleteProductCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

