using SalesManager.Domain.Common;

namespace SalesManager.Domain.Entities;

public class User : BaseEntity
{
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string Role { get; set; }
    public bool IsActive { get; set; }
    
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
