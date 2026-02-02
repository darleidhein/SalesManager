using SalesManager.Domain.Entities;

namespace SalesManager.Application.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<IEnumerable<Customer>> GetActiveCustomersAsync();
}
