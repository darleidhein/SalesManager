using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesManager.Domain.Entities;

namespace SalesManager.Infrastructure.Data.Configurations;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18,2)");

        builder.HasOne(e => e.Sale)
               .WithMany(s => s.SaleItems)
               .HasForeignKey(e => e.SaleId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Product)
               .WithMany(p => p.SaleItems)
               .HasForeignKey(e => e.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
