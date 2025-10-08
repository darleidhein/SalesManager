using SalesManager.Domain.Common;

namespace SalesManager.Domain.Entities;

public class Customer : BaseEntity
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
    public bool IsActive { get; set; }
    
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
