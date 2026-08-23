using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VertexERP.Domain.Modules.Inventory.Entities;

namespace VertexERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class StockConfiguration : IEntityTypeConfiguration<Stock>
{
    public void Configure(EntityTypeBuilder<Stock> builder)
    {
        builder.ToTable("Stocks");

        builder.HasKey(x => new
        {
            x.ProductId,
            x.WarehouseId
        });

        builder.Property(x => x.Quantity)
            .HasPrecision(18, 3)
            .HasDefaultValue(0);

        builder.Property(x => x.ReservedQuantity)
            .HasPrecision(18, 3)
            .HasDefaultValue(0);

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.HasOne(x => x.Product)
             .WithMany()
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}