using Mushka.Application.Orders.Queries.GetOrderDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Orders;
using System.Collections.Generic;
using System.Linq;

namespace Mushka.Application.Orders.Converters;

public sealed class OrderDetailsConverter : IOrderDetailsConverter
{
    public OrderDetailsReadModel ToReadModel(Order order, IEnumerable<Product> products)
    {
        var variants = (products ?? Enumerable.Empty<Product>())
            .SelectMany(product => product.Variants.Select(variant => (Product: product, Variant: variant)))
            .GroupBy(item => item.Variant.Sku)
            .ToDictionary(group => group.Key, group => group.First());

        // Accessories (postcards, packaging, etc.) go first.
        var lines = order.Lines
            .Select(line => (Line: line, Catalog: variants.TryGetValue(line.Sku, out var found) ? found : ((Product Product, ProductVariant Variant)?)null))
            .OrderByDescending(item => item.Catalog?.Product.IsAccessory ?? false)
            .Select(item => ToLine(item.Line, item.Catalog?.Product, item.Catalog?.Variant))
            .ToList();

        return new OrderDetailsReadModel(
            order.Id,
            order.Number.Value,
            order.OrderDate,
            order.Total.Value,
            order.PaymentMethod,
            order.Discount.Percent,
            order.Profit,
            order.DeliveryAddress?.Region,
            order.DeliveryAddress?.City,
            order.Type == OrderType.Wholesale,
            order.Notes,
            ToCustomer(order.Customer),
            lines);
    }

    private static OrderCustomerReadModel ToCustomer(CustomerInfo customer) =>
        new OrderCustomerReadModel(
            customer.Name.FirstName,
            customer.Name.LastName,
            customer.Phone.Value,
            customer.Email?.Value);

    private static OrderLineReadModel ToLine(OrderLine line, Product? product, ProductVariant? variant) =>
        new OrderLineReadModel(
            line.Sku.Value,
            product?.Name,
            variant?.SizeName,
            line.Quantity.Value,
            line.UnitPrice.Value,
            line.CostPrice.Value);
}
