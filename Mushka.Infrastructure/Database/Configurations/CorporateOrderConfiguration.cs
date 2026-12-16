using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class CorporateOrderConfiguration : IEntityTypeConfiguration<CorporateOrder>
{
    public void Configure(EntityTypeBuilder<CorporateOrder> builder)
    {
        builder.ToTable("CorporateOrders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.Number)
            .HasConversion(v => v.Value, v => new OrderNumber(v))
            .HasMaxLength(ColumnSize.Tiny)
            .IsRequired();
        builder.HasIndex(o => o.Number).IsUnique();

        builder.Property(o => o.OrderDate);

        // Enum stays numeric (default) so legacy rows (1..4) keep working
        builder.Property(o => o.PaymentMethod);

        builder.OwnsOne(o => o.Client, c =>
        {
            c.Property(x => x.CompanyName).HasColumnName("CompanyName").HasMaxLength(ColumnSize.Large);
            c.Property(x => x.ContactPerson).HasColumnName("ContactPerson").HasMaxLength(ColumnSize.Large);
            c.Property(x => x.Email).HasColumnName("Email").HasMaxLength(ColumnSize.Large);
            c.Property(x => x.Phone).HasColumnName("Phone").HasMaxLength(ColumnSize.Tiny);
        });

        builder.Property(o => o.Tax)
            .HasConversion(v => v.Percent, v => new TaxRate(v));

        builder
            .OwnsOne(o => o.Prepayment, p =>
            {
                p.Property(x => x.Method).HasColumnName("Prepayment_Method");
                p.ConfigureMoney(x => x.Sum, "Prepayment_Sum");
            })
            .Navigation(e => e.Prepayment)
            .IsRequired(false);

        builder
            .OwnsOne(e => e.DeliveryPayment, dp =>
            {
                dp.Property(x => x.Method).HasColumnName("DeliveryPayment_Method");
                dp.ConfigureMoney(x => x.Sum, "DeliveryPayment_Sum");
            })
            .Navigation(e => e.DeliveryPayment)
            .IsRequired(false);

        builder
            .OwnsOne(e => e.DeliveryAddress, da =>
            {
                da.Property(x => x.City).HasColumnName("DeliveryAddress_City").HasMaxLength(ColumnSize.Medium);
                da.Property(x => x.Region).HasColumnName("DeliveryAddress_Region").HasMaxLength(ColumnSize.Medium);
            })
            .Navigation(e => e.DeliveryAddress)
            .IsRequired(false);

        builder.ConfigureMoney(o => o.Total);

        builder.Property(o => o.Notes).HasMaxLength(ColumnSize.Max);

        builder.Property(o => o.Profit).HasPrecision(18, 2);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder
            .OwnsMany(o => o.Lines, builder =>
            {
                builder.ToTable("CorporateOrderLines");

                builder
                    .WithOwner()
                    .HasForeignKey("CorporateOrderId");

                builder.Property(i => i.Name)
                    .HasMaxLength(ColumnSize.Huge)
                    .IsRequired();

                builder.Property(i => i.Quantity)
                    .HasConversion(v => v.Value, v => new Quantity(v));

                builder.ConfigureMoney(i => i.UnitPrice);
                builder.ConfigureMoney(i => i.CostPrice);

            })
            .Navigation(o => o.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
