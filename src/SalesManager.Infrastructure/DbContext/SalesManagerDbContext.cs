using Microsoft.EntityFrameworkCore;
using SalesManager.Domain.Entities;
using SalesManager.Infrastructure.Configurations;

namespace SalesManager.Infrastructure;

public class SalesManagerDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public SalesManagerDbContext(DbContextOptions<SalesManagerDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new SaleConfiguration());
        modelBuilder.ApplyConfiguration(new SaleItemConfiguration());
    }
}
