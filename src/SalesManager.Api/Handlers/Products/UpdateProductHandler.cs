using AutoMapper;
using MediatR;
using SalesManager.Api.Commands.Products;
using SalesManager.Domain.DTOs;
using SalesManager.Domain.Interfaces;

namespace SalesManager.Api.Handlers.Products;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        // Verifica se o produto existe
        var existingProduct = await _productRepository.GetByIdAsync(request.Id);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");
        }

        // Verifica se o SKU já está em uso por outro produto
        if (!string.IsNullOrWhiteSpace(request.Sku))
        {
            var productWithSku = await _productRepository.GetBySkuAsync(request.Sku);
            if (productWithSku != null && productWithSku.Id != request.Id)
            {
                throw new InvalidOperationException("SKU already exists");
            }
        }

        // Validação de preço
        if (request.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative");
        }

        // Validação de estoque
        if (request.StockQuantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative");
        }

        // Atualiza as propriedades
        existingProduct.Name = request.Name;
        existingProduct.Description = request.Description;
        existingProduct.Price = request.Price;
        existingProduct.StockQuantity = request.StockQuantity;
        existingProduct.Category = request.Category;
        existingProduct.Brand = request.Brand;
        existingProduct.Sku = request.Sku;
        existingProduct.IsActive = request.IsActive;
        existingProduct.MinStockLevel = request.MinStockLevel;

        await _productRepository.UpdateAsync(existingProduct);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProductDto>(existingProduct);
    }
}

