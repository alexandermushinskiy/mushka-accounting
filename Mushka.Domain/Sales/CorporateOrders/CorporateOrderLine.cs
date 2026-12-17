using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Sales.CorporateOrders;

/// <summary>
/// One custom product of a deal: a design / size / variant agreed with the client and produced to order.
/// It is NOT a catalog product: no SKU, no link to Catalog or Inventory.
/// Has no identity of its own. Immutable; when lines change, the aggregate replaces them.
/// </summary>
public sealed class CorporateOrderLine : ValueObject
{
    public string Name { get; private set; }
    public Quantity Quantity { get; private set; }
    public Money UnitPrice { get; private set; }   // agreed price per unit
    public Money CostPrice { get; private set; }   // our production cost per unit

    // Computed, not persisted
    public Money Total => UnitPrice.Multiply(Quantity.Value);
    public Money CostTotal => CostPrice.Multiply(Quantity.Value);

    public CorporateOrderLine(string name, Quantity quantity, Money unitPrice, Money costPrice)
    {
        DomainValidationException.ThrowIfNullOrWhiteSpace(name);
        DomainValidationException.ThrowIfNull(quantity);
        DomainValidationException.ThrowIfNull(unitPrice);
        DomainValidationException.ThrowIfNull(costPrice);

        Name = name.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        CostPrice = costPrice;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return Quantity;
        yield return UnitPrice;
        yield return CostPrice;
    }

#pragma warning disable CS8618
    private CorporateOrderLine()
#pragma warning restore CS8618
    {
    }
}
