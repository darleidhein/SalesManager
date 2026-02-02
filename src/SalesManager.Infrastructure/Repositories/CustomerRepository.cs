using Microsoft.EntityFrameworkCore;
using SalesManager.Domain.Entities;
using SalesManager.Application.Interfaces;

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
            .AsNoTracking()
            .AnyAsync(c => c.Email == email);
    }

    public async Task<IEnumerable<Customer>> GetActiveCustomersAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.IsActive)
            .ToListAsync();
    }
}
