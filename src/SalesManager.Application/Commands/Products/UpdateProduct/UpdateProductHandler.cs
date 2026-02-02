using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;

namespace SalesManager.Application.Commands.Products.UpdateProduct;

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
        var existingProduct = await _productRepository.GetByIdAsync(request.Id);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {request.Id} not found");
        }

        if (!string.IsNullOrWhiteSpace(request.Sku))
        {
            var productWithSku = await _productRepository.GetBySkuAsync(request.Sku);
            if (productWithSku != null && productWithSku.Id != request.Id)
            {
                throw new InvalidOperationException("SKU already exists");
            }
        }

        if (request.Price < 0)
            throw new ArgumentException("Price cannot be negative");

        if (request.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative");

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
