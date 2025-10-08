using SalesManager.Domain.Common;

namespace SalesManager.Domain.Entities;

public class Sale : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Completed"; // Completed, Cancelled, Pending
    public string? Notes { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public required string PaymentMethod { get; set; }
    
    public required Customer Customer { get; set; }
    public required User User { get; set; }
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
