using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Legacy.Domain.Entities;

namespace Mushka.Legacy.Infrastructure.DataAccess.Database.Configurations
{
    internal class SupplyProductConfig : IEntityTypeConfiguration<SupplyProduct>
    {
        public void Configure(EntityTypeBuilder<SupplyProduct> builder)
        {
            builder.ToTable("SupplyProducts");

            builder.HasKey(dp => new { dp.ProductId, dp.SupplyId });

            builder.HasOne(dp => dp.Product)
                .WithMany(product => product.Supplies)
                .HasForeignKey(dp => dp.ProductId);

            builder.HasOne(dp => dp.Supply)
                .WithMany(del => del.Products)
                .HasForeignKey(dp => dp.SupplyId);

            builder.Property(dp => dp.UnitPrice)
                .HasColumnName("UnitPrice")
                .HasColumnType("Money")
                .IsRequired();

            builder.Property(dp => dp.CostPrice)
                .HasColumnName("CostPrice")
                .HasColumnType("Money")
                .IsRequired();

            builder.Property(ps => ps.Quantity)
                .HasColumnName("Quantity")
                .IsRequired();
        }
    }
}