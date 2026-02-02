using SalesManager.Application.DTOs;
using SalesManager.Domain.Entities;

namespace SalesManager.Application.Interfaces;

public interface ISaleRepository : IRepository<Sale>
{
    Task<IEnumerable<Sale>> GetSalesByCustomerAsync(Guid customerId);
    Task<IEnumerable<Sale>> GetSalesByUserAsync(Guid userId);
    Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Sale?> GetSaleWithItemsAsync(Guid saleId);
    Task<decimal> GetTotalSalesAmountAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<SaleListDto>> GetSalesListOptimizedAsync(DateTime? startDate = null, DateTime? endDate = null);
}
