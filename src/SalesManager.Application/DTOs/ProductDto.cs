namespace SalesManager.Application.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Sku { get; set; }
    public bool IsActive { get; set; }
    public decimal? MinStockLevel { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateProductDto
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Sku { get; set; }
    public decimal? MinStockLevel { get; set; }
}

public class UpdateProductDto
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
}
