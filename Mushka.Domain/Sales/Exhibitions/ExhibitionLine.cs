using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.Exhibitions;

/// <summary>
/// A line has no identity of its own: within the aggregate it is identified by its SKU.
/// Immutable; when lines change, the aggregate replaces them.
/// </summary>
public sealed class ExhibitionLine : ValueObject
{
    public Sku Sku { get; private set; }
    public Quantity Quantity { get; private set; }
    public Money UnitPrice { get; private set; }   // price the visitor paid per unit
    public Money CostPrice { get; private set; }   // our purchase cost per unit

    // Computed, not persisted
    public Money Total => UnitPrice.Multiply(Quantity.Value);
    public Money CostTotal => CostPrice.Multiply(Quantity.Value);

    public ExhibitionLine(Sku sku, Quantity quantity, Money unitPrice, Money costPrice)
    {
        DomainValidationException.ThrowIfNull(sku);
        DomainValidationException.ThrowIfNull(quantity);
        DomainValidationException.ThrowIfNull(unitPrice);
        DomainValidationException.ThrowIfNull(costPrice);

        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
        CostPrice = costPrice;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Sku;
        yield return Quantity;
        yield return UnitPrice;
        yield return CostPrice;
    }

#pragma warning disable CS8618
    // Required by EF Core
    private ExhibitionLine()
#pragma warning restore CS8618
    {
    }
}