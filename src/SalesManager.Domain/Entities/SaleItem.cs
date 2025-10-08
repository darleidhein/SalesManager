using SalesManager.Domain.Common;

namespace SalesManager.Domain.Entities;

public class SaleItem : BaseEntity
{
    public Guid SaleId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? DiscountAmount { get; set; }
    
    public required Sale Sale { get; set; }
    public required Product Product { get; set; }
}
