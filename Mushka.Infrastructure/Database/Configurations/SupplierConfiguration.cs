using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Infrastructure.Database.Constants;

namespace Mushka.Infrastructure.Database.Configurations;

internal class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Name).HasMaxLength(ColumnSize.Large).IsRequired();
        builder.HasIndex(s => s.Name);

        builder.Property(s => s.Address).HasMaxLength(ColumnSize.Huge);
        builder.Property(s => s.Email).HasMaxLength(ColumnSize.Large);
        builder.Property(s => s.WebSite).HasMaxLength(ColumnSize.Large);
        builder.Property(s => s.Service).HasMaxLength(ColumnSize.Huge);
        builder.Property(s => s.Notes).HasMaxLength(ColumnSize.Max);
        builder.Property(s => s.CreatedOn);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder
            .OwnsMany(s => s.ContactPersons, builder =>
            {
                builder.ToTable("SupplierContactPersons");

                builder
                    .WithOwner()
                    .HasForeignKey("SupplierId");

                // A value object has no identity of its own: the key is a technical one that only the table needs.
                builder.Property<int>("Id").ValueGeneratedOnAdd();
                builder.HasKey("Id");

                builder.Property(c => c.Name).HasMaxLength(ColumnSize.Large).IsRequired();
                builder.Property(c => c.Email).HasMaxLength(ColumnSize.Large);
                builder.Property(c => c.Phones).HasMaxLength(ColumnSize.Large);
            })
            .Navigation(s => s.ContactPersons)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .OwnsMany(s => s.PaymentCards, builder =>
            {
                builder.ToTable("PaymentCards");

                builder
                    .WithOwner()
                    .HasForeignKey("SupplierId");

                // A value object has no identity of its own: the key is a technical one that only the table needs.
                builder.Property<int>("Id").ValueGeneratedOnAdd();
                builder.HasKey("Id");

                builder.Property(c => c.Number)
                    .HasConversion(v => v.Value, v => new CardNumber(v))
                    .HasMaxLength(ColumnSize.Tiny)
                    .IsRequired();

                builder.Property(c => c.Owner).HasMaxLength(ColumnSize.Large).IsRequired();
            })
            .Navigation(s => s.PaymentCards)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
