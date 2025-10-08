using Microsoft.EntityFrameworkCore;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Data;

namespace SalesManager.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(SalesManagerDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Verificação não precisa rastrear
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Verificação não precisa rastrear
            .AnyAsync(u => u.Email == email);
    }
}
