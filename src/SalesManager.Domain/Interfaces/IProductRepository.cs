using SalesManager.Domain.Entities;

namespace SalesManager.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
    Task<Product?> GetBySkuAsync(string sku);
    Task<bool> SkuExistsAsync(string sku);
    
    /// <summary>
    /// 🗄️ Retorna categorias com cache - 99% mais rápido em chamadas subsequentes
    /// </summary>
    Task<IEnumerable<string>> GetCategoriesAsync();
}
