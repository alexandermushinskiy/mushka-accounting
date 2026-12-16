using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("StockItems");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder
            .ConfigureSku(l => l.Sku)
            .IsRequired();
        // one StockItem per SKU
        builder.HasIndex(s => s.Sku).IsUnique();

        builder
            .Property(s => s.OnHand)
            .HasConversion(v => v.Value, v => new Quantity(v));

        builder.Property<byte[]>("RowVersion").IsRowVersion();
    }
}
