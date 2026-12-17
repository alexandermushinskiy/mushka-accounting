using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Orders.Queries.GetDefaultProducts;
using Mushka.Application.Providers;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Orders.Queries;

public class GetDefaultOrderProductsQueryHandlerTests
{
    private static readonly Guid PostcardId = Guid.Parse("07DF9000-2680-43E7-BA2C-D4F0C48A8CB5");
    private static readonly Guid PackageId = Guid.Parse("A6BBAD88-3820-4972-8AE9-FC931A62A1E7");

    private readonly Mock<IProductRepository> _productRepository;
    private readonly Mock<IStockItemRepository> _stockRepository;
    private readonly Mock<ICostPriceProvider> _costPriceProvider;
    private readonly GetDefaultOrderProductsQueryHandler _handler;

    public GetDefaultOrderProductsQueryHandlerTests()
    {
        _productRepository = new Mock<IProductRepository>();
        _stockRepository = new Mock<IStockItemRepository>();
        _costPriceProvider = new Mock<ICostPriceProvider>();

        _handler = new GetDefaultOrderProductsQueryHandler(
            _productRepository.Object,
            _stockRepository.Object,
            _costPriceProvider.Object);
    }

    [Fact]
    public async Task Handle_ReturnsDefaultProductsInStock_WithCostPriceCalculatedFromStockQuantity()
    {
        var postcard = CreateNewProduct("Postcard", ProductType.Auxiliary, PostcardId, "PC-1", null);
        var package = CreateNewProduct("Package", ProductType.Packaging, PackageId, "PK-1", null);
        var other = CreateNewProduct("Socks", ProductType.Socks, Guid.NewGuid(), "SK-1", "M");
        var products = new[] { postcard, package, other };
        var stock = new[]
        {
            CreateNewStock("PC-1", 4),
            CreateNewStock("PK-1", 0),
            CreateNewStock("SK-1", 9)
        };

        _productRepository
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<Product, bool>> predicate, CancellationToken _) =>
                products.Where(predicate.Compile()).ToList());
        
        _stockRepository
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<StockItem, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<StockItem, bool>> predicate, CancellationToken _) =>
                stock.Where(predicate.Compile()).ToList());
        
        _costPriceProvider
            .Setup(provider => provider.CalculateAsync(new Sku("PC-1"), 4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2.5m);

        var actual = await _handler.Handle(new GetDefaultOrderProductsQuery(), CancellationToken.None);

        var product = actual.Should().ContainSingle().Subject;
        product.Sku.Should().Be("PC-1");
        product.Name.Should().Be("Postcard");
        product.SizeName.Should().BeNull();
        product.Quantity.Should().Be(1);
        product.UnitPrice.Should().Be(0);
        product.CostPrice.Should().Be(2.5m);
    }

    private static Product CreateNewProduct(string name, ProductType type, Guid variantId, string sku, string? size)
    {
        var product = TestProducts.Create(name, type, variantId, new Sku(sku), Product.IsHosiery(type) ? new HosieryVariantDetails(new Size(size!)) : null, new Money(10));
        return product;
    }

    private static StockItem CreateNewStock(string sku, int onHand)
    {
        var item = new StockItem(Guid.NewGuid(), new Sku(sku));
        if (onHand > 0)
        {
            item.Receive(new Quantity(onHand));
        }

        return item;
    }
}

