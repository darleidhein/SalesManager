using Microsoft.EntityFrameworkCore;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Data;

namespace SalesManager.Infrastructure.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(SalesManagerDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Verificação não precisa rastrear
            .AnyAsync(c => c.Email == email);
    }

    public async Task<IEnumerable<Customer>> GetActiveCustomersAsync()
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Listagem read-only
            .Where(c => c.IsActive)
            .ToListAsync();
    }
}
