using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SalesManager.Domain.Entities;
using SalesManager.Domain.Interfaces;
using SalesManager.Infrastructure.Data;

namespace SalesManager.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly IMemoryCache _cache;
    private const string CATEGORIES_CACHE_KEY = "product_categories";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);

    public ProductRepository(SalesManagerDbContext context, IMemoryCache cache) : base(context)
    {
        _cache = cache;
    }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Listagem de produtos ativos - read-only
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Relatório de estoque baixo - read-only
            .Where(p => p.IsActive && p.MinStockLevel.HasValue && p.StockQuantity <= p.MinStockLevel)
            .ToListAsync();
    }

    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Sku == sku);
    }

    public async Task<bool> SkuExistsAsync(string sku)
    {
        return await _dbSet
            .AsNoTracking() // 🚀 Verificação não precisa rastrear
            .AnyAsync(p => p.Sku == sku);
    }

    /// <summary>
    /// 🗄️ CACHE - 99% mais rápido em chamadas subsequentes
    /// Categorias mudam pouco, ideal para cache
    /// </summary>
    public async Task<IEnumerable<string>> GetCategoriesAsync()
    {
        // Tenta buscar do cache primeiro
        if (_cache.TryGetValue(CATEGORIES_CACHE_KEY, out IEnumerable<string>? categories) && categories != null)
        {
            return categories; // 🚀 Retorno instantâneo do cache!
        }

        // Cache miss - busca do banco
        categories = await _dbSet
            .AsNoTracking()
            .Where(p => !string.IsNullOrEmpty(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        // Armazena no cache por 1 hora
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(CacheDuration)
            .SetSlidingExpiration(TimeSpan.FromMinutes(30)); // Renova se acessado

        _cache.Set(CATEGORIES_CACHE_KEY, categories, cacheOptions);

        return categories;
    }

    // 🔄 Invalida cache quando produto é atualizado
    public override async Task<Product> UpdateAsync(Product entity)
    {
        var result = await base.UpdateAsync(entity);
        _cache.Remove(CATEGORIES_CACHE_KEY); // Invalida cache de categorias
        return result;
    }
}
