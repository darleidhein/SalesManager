using AutoMapper;
using MediatR;
using SalesManager.Application.DTOs;
using SalesManager.Application.Interfaces;
using SalesManager.Domain.Entities;

namespace SalesManager.Application.Commands.Sales.CreateSale;

public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, SaleDto>
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateSaleHandler(
        ISaleRepository saleRepository,
        ICustomerRepository customerRepository,
        IUserRepository userRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _saleRepository = saleRepository;
        _customerRepository = customerRepository;
        _userRepository = userRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SaleDto> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // 🔒 TRANSAÇÃO: Garante consistência - se algo falhar, TUDO volta ao estado anterior
            await _unitOfWork.BeginTransactionAsync();

            // Validate customer exists
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null || !customer.IsActive)
            {
                throw new ArgumentException("Customer not found or inactive");
            }

            // Validate user exists
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null || !user.IsActive)
            {
                throw new ArgumentException("User not found or inactive");
            }

            var sale = new Sale
            {
                CustomerId = request.CustomerId,
                UserId = request.UserId,
                SaleDate = DateTime.UtcNow,
                Notes = request.Notes,
                DiscountAmount = request.DiscountAmount ?? 0,
                TaxAmount = request.TaxAmount ?? 0,
                PaymentMethod = request.PaymentMethod,
                Customer = customer,
                User = user,
                SaleItems = new List<SaleItem>()
            };

            decimal subtotal = 0;

            // Process sale items
            foreach (var itemRequest in request.SaleItems)
            {
                var product = await _productRepository.GetByIdAsync(itemRequest.ProductId);
                if (product == null || !product.IsActive)
                {
                    throw new ArgumentException($"Product with ID {itemRequest.ProductId} not found or inactive");
                }

                if (product.StockQuantity < itemRequest.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.StockQuantity}, Requested: {itemRequest.Quantity}");
                }

                var saleItem = new SaleItem
                {
                    ProductId = itemRequest.ProductId,
                    Quantity = itemRequest.Quantity,
                    UnitPrice = product.Price,
                    DiscountAmount = itemRequest.DiscountAmount ?? 0,
                    TotalPrice = (product.Price * itemRequest.Quantity) - (itemRequest.DiscountAmount ?? 0),
                    Sale = sale,
                    Product = product
                };

                sale.SaleItems.Add(saleItem);
                subtotal += saleItem.TotalPrice;

                // Update product stock
                product.StockQuantity -= itemRequest.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            // Calculate total
            sale.TotalAmount = subtotal - sale.DiscountAmount.Value + sale.TaxAmount.Value;

            await _saleRepository.AddAsync(sale);
            await _unitOfWork.SaveChangesAsync();

            // ✅ COMMIT: Todas as operações foram bem-sucedidas
            await _unitOfWork.CommitTransactionAsync();

            return _mapper.Map<SaleDto>(sale);
        }
        catch
        {
            // ❌ ROLLBACK: Reverte TODAS as mudanças em caso de erro
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
