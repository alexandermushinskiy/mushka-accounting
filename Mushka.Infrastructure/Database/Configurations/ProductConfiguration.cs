using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Catalog.Products;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Name).HasMaxLength(ColumnSize.Large).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(ColumnSize.Max);
        builder.Property(p => p.Type).HasConversion<string>().HasMaxLength(ColumnSize.Tiny);
        builder.OwnsOne(p => p.Hosiery, h =>
        {
            h.Property(x => x.KnitType).HasColumnName("KnitType").HasConversion<string>().HasMaxLength(ColumnSize.Tiny);
            h.Property(x => x.Height).HasColumnName("HeightCm");
        });
        builder.Navigation(p => p.Hosiery);

        builder.Ignore(p => p.IsAccessory);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.OwnsMany(p => p.Variants, builder =>
        {
            builder.ToTable("ProductVariants");
            builder
                .WithOwner()
                .HasForeignKey("ProductId");

            builder
                .ConfigureSku(l => l.Sku)
                .IsRequired();
            // global SKU uniqueness, final safety net
            builder.HasIndex(p => p.Sku).IsUnique();

            // Hosiery-only details live in the same table; the column stays "Size" and is NULL for non-hosiery variants.
            builder.OwnsOne(v => v.Hosiery, h =>
            {
                h.Property(x => x.Size)
                    .HasColumnName("Size")
                    .HasConversion(s => s.Label, s => new Size(s))
                    .HasMaxLength(ColumnSize.Tiny);
            });
            builder.Navigation(v => v.Hosiery);
            
            builder.ConfigureMoney(v => v.Price, "Price");

            builder.Property(v => v.Status).HasConversion<string>().HasMaxLength(ColumnSize.Tiny);

            builder.Ignore(v => v.SizeName);
        });

        // Use the private _variants list, not the read-only wrapper
        builder.Navigation(p => p.Variants).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
