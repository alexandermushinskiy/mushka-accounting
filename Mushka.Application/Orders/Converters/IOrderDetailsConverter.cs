using Mushka.Application.Orders.Queries.GetOrderDetails;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Orders;
using System.Collections.Generic;

namespace Mushka.Application.Orders.Converters;

public interface IOrderDetailsConverter
{
    /// <param name="products">The catalog products that contain the SKUs of the order lines (lines only know the SKU).</param>
    OrderDetailsReadModel ToReadModel(Order order, IEnumerable<Product> products);
}


