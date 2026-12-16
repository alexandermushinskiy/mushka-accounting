using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mushka.Domain.Finance.Expenses;
using Mushka.Infrastructure.Database.Constants;
using Mushka.Infrastructure.Database.Extensions;

namespace Mushka.Infrastructure.Database.Configurations;

internal class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("Expenses");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.ExpenseDate);

        // Enums stay numeric (default) so legacy rows keep their meaning
        builder.Property(e => e.Category);
        builder.HasIndex(e => e.Category);
        builder.Property(e => e.PaymentMethod);

        builder.Property(e => e.Purpose).HasMaxLength(ColumnSize.Huge).IsRequired();
        builder.Property(e => e.SupplierName).HasMaxLength(ColumnSize.Large);
        builder.Property(e => e.Notes).HasMaxLength(ColumnSize.Max);

        builder.ConfigureMoney(e => e.Amount);
    }
}
