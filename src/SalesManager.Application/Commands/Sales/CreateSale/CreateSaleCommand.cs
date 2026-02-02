using MediatR;
using SalesManager.Application.DTOs;

namespace SalesManager.Application.Commands.Sales.CreateSale;

public class CreateSaleCommand : IRequest<SaleDto>
{
    public Guid CustomerId { get; set; }
    public Guid UserId { get; set; }
    public string? Notes { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public List<CreateSaleItemCommand> SaleItems { get; set; } = new();
}

public class CreateSaleItemCommand
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal? DiscountAmount { get; set; }
}
