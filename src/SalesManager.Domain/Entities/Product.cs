using SalesManager.Domain.Common;

namespace SalesManager.Domain.Entities;

public class Product : BaseEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Sku { get; set; }
    public bool IsActive { get; set; }
    public decimal? MinStockLevel { get; set; }
    
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
