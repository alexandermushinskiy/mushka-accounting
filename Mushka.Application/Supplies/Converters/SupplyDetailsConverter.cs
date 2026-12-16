using Mushka.Application.Supplies.Queries.GetSupplyDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using System.Collections.Generic;
using System.Linq;

namespace Mushka.Application.Supplies.Converters;

public sealed class SupplyDetailsConverter : ISupplyDetailsConverter
{
    public SupplyDetailsReadModel ToReadModel(Supply supply, Supplier? supplier, IEnumerable<Product> products)
    {
        var variants = (products ?? Enumerable.Empty<Product>())
            .SelectMany(product => product.Variants.Select(variant => (Product: product, Variant: variant)))
            .ToDictionary(item => item.Variant.Sku);
        
        var supplierInfo = new SupplierInfoReadModel(supply.SupplierId, supplier?.Name);
        var productsAmount = supply.Lines.Sum(line => line.Quantity.Value);
        var lines = supply.Lines
            .Select(line => ToLine(line, variants.GetValueOrDefault(line.Sku)))
            .ToList();

        var readModel = new SupplyDetailsReadModel(
            supply.Id,
            supply.RequestDate,
            supply.ReceivedDate,
            supply.Description,
            supply.Cost.Value,
            supply.PaymentMethod,
            supply.Prepayment?.Sum.Value,
            supply.Prepayment?.Method,
            supply.DeliveryPayment?.Sum.Value,
            supply.DeliveryPayment?.Method,
            supply.BankFee.Value,
            supply.TotalCost.Value,
            productsAmount,
            supply.Notes,
            supplierInfo,
            lines);
        return readModel;
    }

    private static SupplyLineReadModel ToLine(SupplyLine line, (Product Product, ProductVariant Variant) catalog)
    {
        var sizeName = catalog.Variant?.SizeName;

        var lineReadModel = new SupplyLineReadModel(
            line.Sku.Value,
            catalog.Product?.Name,
            sizeName,
            line.UnitPrice.Value,
            line.Quantity.Value,
            line.CostPrice.Value);
        return lineReadModel;
    }
}
