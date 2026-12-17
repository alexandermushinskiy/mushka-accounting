using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class ExhibitionConfiguration : IEntityTypeConfiguration<Exhibition>
{
    public void Configure(EntityTypeBuilder<Exhibition> builder)
    {
        builder.ToTable("Exhibitions");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Name).HasMaxLength(ColumnSize.Large).IsRequired();
        builder.Property(e => e.FromDate);
        builder.Property(e => e.ToDate);
        builder.HasIndex(e => e.FromDate);
        builder.Property(e => e.City).HasMaxLength(ColumnSize.Medium);
        builder.Property(e => e.Notes).HasMaxLength(ColumnSize.Max);

        builder
            .OwnsOne(e => e.ParticipationCost, builder =>
            {
                builder.Property(x => x.Method).HasColumnName($"ParticipationCost_Method");
                builder.ConfigureMoney(x => x.Sum, "ParticipationCost_Sum");
            })
            .Navigation(e => e.ParticipationCost)
            .IsRequired(false);

        builder
            .OwnsOne(e => e.AccommodationCost, builder =>
            {
                builder.Property(x => x.Method).HasColumnName($"AccommodationCost_Method");
                builder.ConfigureMoney(x => x.Sum, "AccommodationCost_Sum");
            })
            .Navigation(e => e.AccommodationCost)
            .IsRequired(false);

        builder
            .OwnsOne(e => e.FareCost, builder =>
            {
                builder.Property(x => x.Method).HasColumnName($"FareCost_Method");
                builder.ConfigureMoney(x => x.Sum, "FareCost_Sum");
            })
            .Navigation(e => e.FareCost)
            .IsRequired(false);

        builder.ConfigureMoney(e => e.Revenue);
        builder.Property(e => e.Profit).HasPrecision(18, 2);

        builder.Property<byte[]>("RowVersion").IsRowVersion();

        builder.OwnsMany(e => e.Lines, builder =>
        {
            builder.ToTable("ExhibitionLines");

            builder
                .WithOwner()
                .HasForeignKey("ExhibitionId");

            builder.ConfigureSku(l => l.Sku);
            builder.ConfigureQuantity(l => l.Quantity);
            builder.ConfigureMoney(l => l.UnitPrice);
            builder.ConfigureMoney(l => l.CostPrice);

            // One line per SKU per exhibition
            builder.HasIndex("ExhibitionId", nameof(ExhibitionLine.Sku)).IsUnique();
        });

        builder.Navigation(o => o.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
