using Microsoft.EntityFrameworkCore;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Infrastructure.Database.Constants;
using Old = Mushka.Legacy.Domain.Entities;
using OldDb = Mushka.Legacy.Infrastructure.DataAccess.Database.MushkaDbContext;

namespace Mushka.DataMigration;

/// <summary>
/// Reads the legacy database and builds the new aggregates from it.
/// Totals, profits and quantities are copied exactly as stored in the legacy rows (never recalculated).
/// Aggregate ids are the legacy ids, so references between aggregates stay valid.
/// </summary>
internal sealed class LegacyMapper(OldDb db, Conv conv, Report report)
{
    private const int SkuMaxLength = ColumnSize.Small;

    // The legacy model has no colors: every migrated variant gets this one.
    // Legacy Product.Id -> the SKU (normalized) of its new ProductVariant. Order/supply/exhibition lines use it.
    private readonly Dictionary<Guid, string> _skuByLegacyProductId = new();

    public async Task<MappedData> MapAllAsync(CancellationToken ct)
    {
        var (products, stockItems) = await MapCatalogAsync(ct);

        return new MappedData
        {
            Products = products,
            StockItems = stockItems,
            Suppliers = await MapSuppliersAsync(ct),
            Supplies = await MapSuppliesAsync(ct),
            Orders = await MapOrdersAsync(ct),
            CorporateOrders = await MapCorporateOrdersAsync(ct),
            Exhibitions = await MapExhibitionsAsync(ct),
            Expenses = await MapExpensesAsync(ct)
        };
    }

    // ------------------------------------------------------------------ catalog

    // Legacy: one Product row per (Name, Size) with Category, VendorCode, Quantity.
    // New:    Product (Name + Category) -> ProductVariants (one per legacy row: SKU = VendorCode, Size)
    //         and one StockItem per SKU holding the legacy Quantity.
    private async Task<(List<Product> Products, List<StockItem> StockItems)> MapCatalogAsync(CancellationToken ct)
    {
        var categories = await db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var sizes = await db.Sizes.AsNoTracking().ToDictionaryAsync(s => s.Id, ct);
        var legacyProducts = (await db.Products.AsNoTracking().ToListAsync(ct)).OrderBy(p => p.Id).ToList();

        var products = new List<Product>();
        var stockItems = new List<StockItem>();
        var usedSkus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var typeLog = new HashSet<string>();

        var groups = legacyProducts
            .GroupBy(p => ((p.Name ?? string.Empty).Trim().ToUpperInvariant(), p.CategoryId))
            .OrderBy(g => g.Min(p => p.Id));

        foreach (var group in groups)
        {
            var items = group.OrderBy(p => p.Id).ToList();
            var first = items[0];

            categories.TryGetValue(first.CategoryId, out var category);
            var type = MapProductType(category?.Name, first.Name);
            typeLog.Add($"{type,-10} {first.Name}  [{category?.Name}]");

            (string Name, object? Value)[] productValues =
            [
                ("Id", first.Id),
                ("Name", first.Name ?? string.Empty),
                ("Description", null),
                ("Type", type)
            ];
            // Legacy hosiery has no knit type and height: it gets the "not set" values until it is edited.
            Product product = Product.IsHosiery(type)
                ? Raw.Make<HosieryProduct>([.. productValues, ("KnitType", KnitType.None), ("Height", 0)])
                : Raw.Make<AccessoryProduct>(productValues);

            foreach (var legacy in items)
            {
                var skuText = UniqueSku(legacy, usedSkus);
                var sku = conv.ToSku(skuText, $"Product {legacy.Id}");
                _skuByLegacyProductId[legacy.Id] = sku.Value;

                var sizeLabel = legacy.SizeId is { } sizeId && sizes.TryGetValue(sizeId, out var size)
                    ? size.Name
                    : null;
                // Size exists only for hosiery. A legacy hosiery without a size can't be expressed in the new model,
                // so it is migrated without hosiery variant details.
                var variantSize = Product.IsHosiery(type) ? conv.ToSize(sizeLabel, $"Product {legacy.Id}") : null;
                HosieryVariantDetails? variantHosiery = variantSize is null ? null : new HosieryVariantDetails(variantSize);

                var variant = Raw.Make<ProductVariant>(
                    ("Id", legacy.Id),
                    ("Sku", sku),
                    ("Hosiery", variantHosiery),
                    ("Price", conv.ToMoney(legacy.RecommendedPrice ?? 0m, $"Product {legacy.Id} price")),
                    ("Status", legacy.IsArchival ? VariantStatus.Archived : VariantStatus.Active));

                Raw.AddTo(product, "_variants", variant);

                stockItems.Add(Raw.Make<StockItem>(
                    ("Id", legacy.Id),
                    ("Sku", conv.ToSku(skuText, $"Product {legacy.Id}")),
                    ("OnHand", conv.ToQuantity(legacy.Quantity, $"Product {legacy.Id} stock"))));
            }

            products.Add(product);
        }

        // Summary per type; the individual products are listed for the non-obvious types.
        foreach (var byType in typeLog.GroupBy(l => l.Split(' ')[0]).OrderBy(g => g.Key))
        {
            report.Info($"  product type {byType.Key}: {byType.Count()} product(s)");

            if (byType.Key is nameof(ProductType.KneeHighs) or nameof(ProductType.Stockings))
            {
                foreach (var line in byType.Order())
                {
                    report.Info($"      {line}");
                }
            }
        }

        return (products, stockItems);
    }

    // There is no ProductType column in the legacy data. Categories are free text:
    //   "Упаковка" -> Packaging, "Вспомогательные" -> Auxiliary;
    //   "Носки" holds socks, knee-highs and stockings together, so within it the product NAME decides:
    //   "Гольфи ..." -> KneeHighs, "Панчохи ..." -> Stockings, anything else -> Socks.
    private static ProductType MapProductType(string? categoryName, string? productName)
    {
        var category = (categoryName ?? string.Empty).Trim().ToLowerInvariant();
        var product = (productName ?? string.Empty).Trim().ToLowerInvariant();

        if (category.Contains("упаков") || category.Contains("packag"))
        {
            return ProductType.Packaging;
        }

        if (category.Contains("вспомогат") || category.Contains("auxiliar"))
        {
            return ProductType.Auxiliary;
        }

        if (ContainsAny(product, "гольф", "knee"))
        {
            return ProductType.KneeHighs;
        }

        if (ContainsAny(product, "панчох", "чулк", "колгот", "stocking", "tights"))
        {
            return ProductType.Stockings;
        }

        return ProductType.Socks;
    }

    private static bool ContainsAny(string text, params string[] fragments) =>
        fragments.Any(text.Contains);

    // SKU = VendorCode. It is globally unique in the new schema (the legacy index is case-insensitive too),
    // but make sure of it: a blank or repeated code gets a suffix instead of failing the whole product.
    private string UniqueSku(Old.Product legacy, ISet<string> used)
    {
        var code = (legacy.VendorCode ?? string.Empty).Trim();

        if (code.Length == 0)
        {
            code = $"NOSKU-{legacy.Id.ToString("N")[..8]}";
            report.Warn("Product without vendor code, generated SKU", $"Product {legacy.Id} -> {code}");
        }

        var candidate = code;
        for (var n = 2; !used.Add(candidate); n++)
        {
            candidate = $"{code}-{n}";
            report.Warn("Duplicate vendor code, SKU got a suffix", $"Product {legacy.Id}: {code} -> {candidate}");
        }

        if (candidate.Length > SkuMaxLength)
        {
            report.Warn("SKU longer than the new column allows (row will fail)", $"Product {legacy.Id}: {candidate}");
        }

        return candidate;
    }

    private CustomerInfo ToCustomerInfo(Old.Customer? customer, Guid customerId, string where)
    {
        if (customer is null)
        {
            report.Warn("Order customer not found, stored as N/A", $"{where}: customer {customerId}");
        }

        var name = conv.ToPersonName(customer?.FirstName, customer?.LastName, $"Customer {customerId}");
        var phone = conv.ToPhone(customer?.Phone, $"Customer {customerId}");
        var email = conv.ToEmail(customer?.Email);

        return Raw.Make<CustomerInfo>(("Name", name), ("Phone", phone), ("Email", email));
    }

    // ------------------------------------------------------------------ suppliers

    private async Task<List<Supplier>> MapSuppliersAsync(CancellationToken ct)
    {
        var legacy = await db.Suppliers.AsNoTracking()
            .Include(s => s.ContactPersons)
            .Include(s => s.PaymentCards)
            .AsSplitQuery()
            .ToListAsync(ct);

        var result = new List<Supplier>();

        foreach (var s in legacy)
        {
            var supplier = Raw.Make<Supplier>(
                ("Id", s.Id),
                ("Name", s.Name ?? string.Empty),
                ("Address", s.Address),
                ("Email", s.Email),
                ("WebSite", s.WebSite),
                ("Service", s.Service),
                ("Notes", s.Notes),
                ("CreatedOn", conv.ToUtc(s.CreatedOn)));

            foreach (var c in s.ContactPersons)
            {
                Raw.AddTo(supplier, "_contactPersons", Raw.Make<ContactPerson>(
                    ("Name", c.Name ?? string.Empty),
                    ("Email", c.Email),
                    ("Phones", c.Phones)));
            }

            foreach (var card in s.PaymentCards)
            {
                Raw.AddTo(supplier, "_paymentCards", Raw.Make<PaymentCard>(
                    ("Number", conv.ToCardNumber(card.Number, $"Payment card {card.Id}")),
                    ("Owner", card.Owner ?? string.Empty)));
            }

            result.Add(supplier);
        }

        return result;
    }

    // ------------------------------------------------------------------ supplies

    // Legacy: Cost, CostMethod, Prepayment(+Method), DeliveryCost(+Method), BankFee, TotalCost, SupplyProducts.
    // New:    same totals as stored, payments folded into Payment, lines keyed by SKU.
    private async Task<List<Supply>> MapSuppliesAsync(CancellationToken ct)
    {
        var legacy = await db.Supplies.AsNoTracking().Include(s => s.Products).AsSplitQuery().ToListAsync(ct);
        var result = new List<Supply>();

        foreach (var s in legacy)
        {
            var where = $"Supply {s.Id}";

            var supply = Raw.Make<Supply>(
                ("Id", s.Id),
                ("SupplierId", s.SupplierId),
                ("Description", s.Description),
                ("RequestDate", conv.ToUtc(s.RequestDate)),
                ("ReceivedDate", conv.ToUtc(s.ReceivedDate)),
                ("PaymentMethod", conv.ToMethod(s.CostMethod)),
                ("Prepayment", conv.ToPayment(s.Prepayment, s.PrepaymentMethod, s.CostMethod, $"{where} prepayment")),
                ("DeliveryPayment", conv.ToPayment(s.DeliveryCost, s.DeliveryCostMethod, s.CostMethod, $"{where} delivery")),
                ("BankFee", conv.ToMoney(s.BankFee ?? 0m, $"{where} bank fee")),
                ("Notes", s.Notes),
                ("Cost", conv.ToMoney(s.Cost, $"{where} cost")),
                ("TotalCost", conv.ToMoney(s.TotalCost, $"{where} total cost")));

            foreach (var p in s.Products)
            {
                var lineWhere = $"{where} line (product {p.ProductId})";

                if (!TrySku(p.ProductId, lineWhere, out var sku))
                {
                    continue;
                }

                Raw.AddTo(supply, "_lines", Raw.Make<SupplyLine>(
                    ("Sku", conv.ToSku(sku, lineWhere)),
                    ("Quantity", conv.ToQuantity(p.Quantity, lineWhere)),
                    ("UnitPrice", conv.ToMoney(p.UnitPrice, lineWhere)),
                    ("CostPrice", conv.ToMoney(p.CostPrice, lineWhere))));
            }

            result.Add(supply);
        }

        return result;
    }

    // ------------------------------------------------------------------ orders

    // Legacy: Cost (charged amount), Discount, IsWholesale, City/Region, OrderProducts.
    // New:    Total, Discount, Type, DeliveryAddress, OrderLines keyed by SKU.
    private async Task<List<Order>> MapOrdersAsync(CancellationToken ct)
    {
        var legacy = await db.Orders.AsNoTracking().Include(o => o.Products).AsSplitQuery().ToListAsync(ct);
        // Legacy customers become a CustomerInfo copied into each of their orders.
        var customers = await db.Customers.AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var result = new List<Order>();

        foreach (var o in legacy)
        {
            var where = $"Order {o.Id}";

            var order = Raw.Make<Order>(
                ("Id", o.Id),
                ("Number", conv.ToOrderNumber(o.Number, where)),
                ("OrderDate", conv.ToUtc(o.OrderDate)),
                ("Type", o.IsWholesale ? OrderType.Wholesale : OrderType.Retail),
                ("Customer", ToCustomerInfo(customers.GetValueOrDefault(o.CustomerId), o.CustomerId, where)),
                ("PaymentMethod", conv.ToMethod(o.CostMethod)),
                ("Discount", conv.ToDiscount(o.Discount, where)),
                ("DeliveryAddress", conv.ToDeliveryAddress(o.City, o.Region, where)),
                ("Notes", o.Notes),
                ("Total", conv.ToMoney(o.Cost, $"{where} total")),
                ("Profit", o.Profit));

            foreach (var p in o.Products)
            {
                var lineWhere = $"{where} line (product {p.ProductId})";

                if (!TrySku(p.ProductId, lineWhere, out var sku))
                {
                    continue;
                }

                Raw.AddTo(order, "_lines", Raw.Make<OrderLine>(
                    ("Sku", conv.ToSku(sku, lineWhere)),
                    ("Quantity", conv.ToQuantity(p.Quantity, lineWhere)),
                    ("UnitPrice", conv.ToMoney(p.UnitPrice, lineWhere)),
                    ("CostPrice", conv.ToMoney(p.CostPrice, lineWhere))));
            }

            result.Add(order);
        }

        return result;
    }

    // ------------------------------------------------------------------ corporate orders

    // Legacy: Cost (total with tax), Tax, company fields flattened on the order, Prepayment, DeliveryCost.
    private async Task<List<CorporateOrder>> MapCorporateOrdersAsync(CancellationToken ct)
    {
        var legacy = await db.CorporateOrders.AsNoTracking().Include(o => o.Products).AsSplitQuery().ToListAsync(ct);
        var result = new List<CorporateOrder>();

        foreach (var o in legacy)
        {
            var where = $"Corporate order {o.Id}";

            var order = Raw.Make<CorporateOrder>(
                ("Id", o.Id),
                ("Number", conv.ToOrderNumber(o.Number, where)),
                ("OrderDate", conv.ToUtc(o.CreatedOn)),
                ("Client", conv.ToClient(o.CompanyName, o.ContactPerson, o.Email, o.Phone, where)),
                ("PaymentMethod", conv.ToMethod(o.CostMethod)),
                ("Tax", conv.ToTax(o.Tax, where)),
                ("Prepayment", conv.ToPayment(o.Prepayment, o.PrepaymentMethod, o.CostMethod, $"{where} prepayment")),
                ("DeliveryPayment", conv.ToPayment(o.DeliveryCost, o.DeliveryCostMethod, o.CostMethod, $"{where} delivery")),
                ("DeliveryAddress", conv.ToDeliveryAddress(o.City, o.Region, where)),
                ("Notes", o.Notes),
                ("Total", conv.ToMoney(o.Cost, $"{where} total")),
                ("Profit", o.Profit));

            foreach (var p in o.Products)
            {
                var lineWhere = $"{where} line {p.Id}";

                Raw.AddTo(order, "_lines", Raw.Make<CorporateOrderLine>(
                    ("Name", p.Name ?? string.Empty),
                    ("Quantity", conv.ToQuantity(p.Quantity, lineWhere)),
                    ("UnitPrice", conv.ToMoney(p.UnitPrice, lineWhere)),
                    ("CostPrice", conv.ToMoney(p.CostPrice, lineWhere))));
            }

            result.Add(order);
        }

        return result;
    }

    // ------------------------------------------------------------------ exhibitions

    // Legacy: DateTime from/to, <cost> + <cost>Method pairs, Profit; no revenue column.
    // New:    DateOnly, Payment values, Revenue = sum of lines (the only value that has to be derived).
    private async Task<List<Exhibition>> MapExhibitionsAsync(CancellationToken ct)
    {
        var legacy = await db.Exhibitions.AsNoTracking().Include(e => e.Products).AsSplitQuery().ToListAsync(ct);
        var result = new List<Exhibition>();

        foreach (var e in legacy)
        {
            var where = $"Exhibition {e.Id}";
            var revenue = e.Products.Sum(p => p.UnitPrice * p.Quantity);

            var exhibition = Raw.Make<Exhibition>(
                ("Id", e.Id),
                ("Name", e.Name ?? string.Empty),
                ("FromDate", Conv.ToDate(e.FromDate)),
                ("ToDate", Conv.ToDate(e.ToDate)),
                ("City", e.City),
                ("ParticipationCost", conv.ToPayment(e.ParticipationCost, e.ParticipationCostMethod, null, $"{where} participation")),
                ("AccommodationCost", conv.ToPayment(e.AccommodationCost, e.AccommodationCostMethod, e.ParticipationCostMethod, $"{where} accommodation")),
                ("FareCost", conv.ToPayment(e.FareCost, e.FareCostMethod, e.ParticipationCostMethod, $"{where} fare")),
                ("Notes", e.Notes),
                ("Revenue", conv.ToMoney(revenue, $"{where} revenue")),
                ("Profit", e.Profit));

            foreach (var p in e.Products)
            {
                var lineWhere = $"{where} line (product {p.ProductId})";

                if (!TrySku(p.ProductId, lineWhere, out var sku))
                {
                    continue;
                }

                Raw.AddTo(exhibition, "_lines", Raw.Make<ExhibitionLine>(
                    ("Sku", conv.ToSku(sku, lineWhere)),
                    ("Quantity", conv.ToQuantity(p.Quantity, lineWhere)),
                    ("UnitPrice", conv.ToMoney(p.UnitPrice, lineWhere)),
                    ("CostPrice", conv.ToMoney(p.CostPrice, lineWhere))));
            }

            result.Add(exhibition);
        }

        return result;
    }

    // ------------------------------------------------------------------ expenses

    private async Task<List<Expense>> MapExpensesAsync(CancellationToken ct)
    {
        var legacy = await db.Expenses.AsNoTracking().ToListAsync(ct);

        return legacy.Select(e => Raw.Make<Expense>(
            ("Id", e.Id),
            ("ExpenseDate", e.CreatedOn),
            ("Category", (ExpenseCategory)(int)e.Category),   // same numeric values in both models
            ("Purpose", e.Purpose ?? string.Empty),
            ("Amount", conv.ToMoney(e.Cost, $"Expense {e.Id}")),
            ("PaymentMethod", conv.ToMethod(e.CostMethod)),
            ("SupplierName", e.SupplierName),
            ("Notes", e.Notes))).ToList();
    }

    // ------------------------------------------------------------------ helpers

    private bool TrySku(Guid legacyProductId, string where, out string sku)
    {
        if (_skuByLegacyProductId.TryGetValue(legacyProductId, out var found))
        {
            sku = found;
            return true;
        }

        report.Error("Line references an unknown product (line skipped)", $"{where}");
        sku = string.Empty;
        return false;
    }
}

internal sealed class MappedData
{
    public required List<Product> Products { get; init; }
    public required List<StockItem> StockItems { get; init; }
    public required List<Supplier> Suppliers { get; init; }
    public required List<Supply> Supplies { get; init; }
    public required List<Order> Orders { get; init; }
    public required List<CorporateOrder> CorporateOrders { get; init; }
    public required List<Exhibition> Exhibitions { get; init; }
    public required List<Expense> Expenses { get; init; }
}
