using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class SupplyConfiguration : IEntityTypeConfiguration<Supply>
{
    public void Configure(EntityTypeBuilder<Supply> builder)
    {
        builder.ToTable("Supplies");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Description).HasMaxLength(ColumnSize.Huge);
        builder.Property(s => s.RequestDate);
        builder.Property(s => s.ReceivedDate);
        builder.HasIndex(s => s.ReceivedDate);

        // Enum stays numeric (default) so legacy rows (1..4) keep working
        builder.Property(s => s.PaymentMethod);
        builder.Property(s => s.Notes).HasMaxLength(ColumnSize.Max);

        builder
            .OwnsOne(s => s.Prepayment, p =>
            {
                p.Property(x => x.Method).HasColumnName("Prepayment_Method");
                p.ConfigureMoney(x => x.Sum, "Prepayment_Sum");
            })
            .Navigation(s => s.Prepayment)
            .IsRequired(false);

        builder
            .OwnsOne(s => s.DeliveryPayment, p =>
            {
                p.Property(x => x.Method).HasColumnName("DeliveryPayment_Method");
                p.ConfigureMoney(x => x.Sum, "DeliveryPayment_Sum");
            })
            .Navigation(s => s.DeliveryPayment)
            .IsRequired(false);

        builder.ConfigureMoney(s => s.BankFee);
        builder.ConfigureMoney(s => s.Cost);
        builder.ConfigureMoney(s => s.TotalCost);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder
            .OwnsMany(s => s.Lines, builder =>
            {
                builder.ToTable("SupplyLines");
                builder
                    .WithOwner()
                    .HasForeignKey("SupplyId");

                builder.ConfigureSku(l => l.Sku)
                    .IsRequired();

                builder.Property(l => l.Quantity).HasConversion(v => v.Value, v => new Quantity(v));

                builder.ConfigureMoney(l => l.UnitPrice);
                builder.ConfigureMoney(l => l.CostPrice);

                // One line per SKU per supply
                builder.HasIndex("SupplyId", nameof(SupplyLine.Sku)).IsUnique();
            })
            .Navigation(s => s.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
