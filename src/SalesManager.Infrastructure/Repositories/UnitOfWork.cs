using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Caching.Memory;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Data;

namespace SalesManager.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly SalesManagerDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(SalesManagerDbContext context, IMemoryCache cache)
    {
        _context = context;
        Users = new UserRepository(_context);
        Customers = new CustomerRepository(_context);
        Products = new ProductRepository(_context, cache);
        Sales = new SaleRepository(_context);
    }

    public IUserRepository Users { get; }
    public ICustomerRepository Customers { get; }
    public IProductRepository Products { get; }
    public ISaleRepository Sales { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
