using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.Number)
            .HasConversion(v => v.Value, v => new OrderNumber(v))
            .HasMaxLength(ColumnSize.Tiny)
            .IsRequired();
        builder.HasIndex(o => o.Number).IsUnique();

        builder.Property(o => o.OrderDate);
        builder.HasIndex(o => o.OrderDate);

        // Enums stay numeric (default) so legacy rows (PaymentMethod 1..4) keep working
        builder.Property(o => o.Type);
        builder.Property(o => o.PaymentMethod);

        builder.OwnsOne(o => o.Customer, customer =>
        {
            customer.OwnsOne(c => c.Name, name =>
            {
                name.Property(n => n.FirstName)
                    .HasColumnName("Customer_FirstName")
                    .HasMaxLength(ColumnSize.Medium)
                    .IsRequired();
                name.Property(n => n.LastName)
                    .HasColumnName("Customer_LastName")
                    .HasMaxLength(ColumnSize.Medium)
                    .IsRequired();
                name.HasIndex(n => n.FirstName);
                name.HasIndex(n => n.LastName);
            });
            customer.Navigation(c => c.Name).IsRequired();

            customer.Property(c => c.Phone)
                .HasColumnName("Customer_Phone")
                .HasConversion(v => v.Value, v => new PhoneNumber(v))
                .HasMaxLength(ColumnSize.Tiny)
                .IsRequired();

            customer.Property(c => c.Email)
                .HasColumnName("Customer_Email")
                .HasConversion(v => v!.Value, v => new EmailAddress(v))
                .HasMaxLength(ColumnSize.Large);
        });
        builder.Navigation(o => o.Customer).IsRequired();
        builder.Property(o => o.Discount)
            .HasConversion(v => v.Percent, v => new Discount(v));

        builder
            .OwnsOne(o => o.DeliveryAddress, c =>
            {
                c.Property(x => x.City).HasColumnName("DeliveryAddress_City").HasMaxLength(ColumnSize.Medium);
                c.Property(x => x.Region).HasColumnName("DeliveryAddress_Region").HasMaxLength(ColumnSize.Medium);
            })
            .Navigation(e => e.DeliveryAddress)
            .IsRequired(false);

        builder.Property(o => o.Notes).HasMaxLength(ColumnSize.Max);

        builder.ConfigureMoney(o => o.Total);
        builder.Property(o => o.Profit).HasPrecision(18, 2);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.OwnsMany(o => o.Lines, builder =>
        {
            builder.ToTable("OrderLines");

            builder
                .WithOwner()
                .HasForeignKey("OrderId");

            builder.ConfigureSku(l => l.Sku)
                .IsRequired();
            builder.Property(l => l.Quantity)
                .HasConversion(v => v.Value, v => new Quantity(v));

            builder.ConfigureMoney(l => l.UnitPrice);
            builder.ConfigureMoney(l => l.CostPrice);

            // One line per SKU per order
            builder.HasIndex("OrderId", nameof(OrderLine.Sku)).IsUnique();
        });

        builder.Navigation(o => o.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
