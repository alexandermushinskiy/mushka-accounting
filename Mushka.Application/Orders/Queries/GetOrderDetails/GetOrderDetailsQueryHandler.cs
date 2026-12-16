using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Orders.Converters;
using Mushka.Application.Exceptions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Orders.Queries.GetOrderDetails;

public sealed class GetOrderDetailsQueryHandler : IQueryHandler<GetOrderDetailsQuery, OrderDetailsReadModel>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderDetailsConverter _converter;

    public GetOrderDetailsQueryHandler(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IOrderDetailsConverter converter)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _converter = converter;
    }

    public async ValueTask<OrderDetailsReadModel> Handle(GetOrderDetailsQuery query, CancellationToken cancellationToken)
    {
        var order = await GetOrder(query.OrderId, cancellationToken);
        // Lines only know the SKU: names and sizes come from the catalog.
        var products = await GetProducts(order.Lines.Select(line => line.Sku), cancellationToken);

        return _converter.ToReadModel(order, products);
    }

    private async Task<Order> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(order, OrderErrors.OrderNotFound);
        return order!;
    }

    private async Task<IEnumerable<Product>> GetProducts(IEnumerable<Sku> skus, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetListAsync(
            product => product.Variants.Any(variant => skus.Contains(variant.Sku)),
            cancellationToken);
        if (!products.Any())
        {
            throw new EntityNotFoundException($"Products with SKUs {string.Join(", ", skus)} are not found.");
        }
        return products;
    }
}
