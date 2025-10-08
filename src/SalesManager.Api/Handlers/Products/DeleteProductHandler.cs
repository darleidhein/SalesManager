using MediatR;
using SalesManager.Api.Commands.Products;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Products;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        // Verifica se o produto existe
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");
        }

        // TODO: Considere fazer soft delete ao invés de hard delete
        // Isso é importante pois o produto pode ter histórico de vendas
        // product.IsActive = false;
        // await _productRepository.UpdateAsync(product);
        
        await _productRepository.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}

