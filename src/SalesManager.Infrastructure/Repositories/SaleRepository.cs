using Microsoft.EntityFrameworkCore;
using SalesManager.Application.DTOs;
using SalesManager.Domain.Entities;
using SalesManager.Application.Interfaces;

namespace SalesManager.Infrastructure.Repositories;

public class SaleRepository : Repository<Sale>, ISaleRepository
{
    public SaleRepository(SalesManagerDbContext context) : base(context)
    {
    }

    public override async Task<IEnumerable<Sale>> GetAllAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.User)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<SaleListDto>> GetSalesListOptimizedAsync(
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _dbSet.AsNoTracking();

        if (startDate.HasValue)
            query = query.Where(s => s.SaleDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.SaleDate <= endDate.Value);

        return await query
            .Select(s => new SaleListDto
            {
                Id = s.Id,
                SaleDate = s.SaleDate,
                TotalAmount = s.TotalAmount,
                Status = s.Status,
                CustomerName = s.Customer.Name,
                UserName = s.User.FullName,
                ItemCount = s.SaleItems.Count
            })
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Sale>> GetSalesByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .Where(s => s.CustomerId == customerId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Sale>> GetSalesByUserAsync(Guid userId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<Sale?> GetSaleWithItemsAsync(Guid saleId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(s => s.Customer)
            .Include(s => s.User)
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .FirstOrDefaultAsync(s => s.Id == saleId);
    }

    public async Task<decimal> GetTotalSalesAmountAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(s => s.Status == "Completed");

        if (startDate.HasValue)
            query = query.Where(s => s.SaleDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(s => s.SaleDate <= endDate.Value);

        return await query.SumAsync(s => s.TotalAmount);
    }
}
