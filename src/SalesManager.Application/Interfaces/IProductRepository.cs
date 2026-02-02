using SalesManager.Domain.Entities;

namespace SalesManager.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
    Task<Product?> GetBySkuAsync(string sku);
    Task<bool> SkuExistsAsync(string sku);
    Task<IEnumerable<string>> GetCategoriesAsync();
}
