using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Finance.Expenses;

public sealed class Expense : AggregateRoot
{
    // legacy name: CreatedOn
    public DateTime ExpenseDate { get; private set; }
    public ExpenseCategory Category { get; private set; }
    // what the money was spent on
    public string Purpose { get; private set; }
    // legacy name: Cost
    public Money Amount { get; private set; }
    // legacy name: CostMethod
    public PaymentMethod PaymentMethod { get; private set; }

    // Who was paid, as free text. Not a reference to a Supplier (see notes).
    public string? SupplierName { get; private set; }

    public string? Notes { get; private set; }

    public Expense(
        Guid id,
        DateTime expenseDate,
        ExpenseCategory category,
        string purpose,
        Money amount,
        PaymentMethod paymentMethod,
        string? supplierName = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(amount);
        DomainValidationException.ThrowIfNullOrWhiteSpace(purpose);

        if (amount.Value <= 0)
        {
            throw new BusinessLogicException("Expense amount must be greater than zero.");
        }

        Id = id;
        ExpenseDate = expenseDate;
        Category = category;
        Purpose = purpose.Trim();
        Amount = amount;
        PaymentMethod = paymentMethod;
        SupplierName = supplierName?.Trim();
        Notes = notes?.Trim();
    }

    public void Update(
        DateTime expenseDate,
        ExpenseCategory category,
        string purpose,
        Money amount,
        PaymentMethod paymentMethod,
        string? supplierName = null,
        string? notes = null)
    {
        DomainValidationException.ThrowIfNull(amount);
        DomainValidationException.ThrowIfNullOrWhiteSpace(purpose);

        if (amount.Value <= 0)
        {
            throw new BusinessLogicException("Expense amount must be greater than zero.");
        }

        ExpenseDate = expenseDate;
        Category = category;
        Purpose = purpose.Trim();
        Amount = amount;
        PaymentMethod = paymentMethod;
        SupplierName = supplierName?.Trim();
        Notes = notes?.Trim();
    }

    // Required by EF Core
#pragma warning disable CS8618
    private Expense()
#pragma warning restore CS8618
    {
    }
}
