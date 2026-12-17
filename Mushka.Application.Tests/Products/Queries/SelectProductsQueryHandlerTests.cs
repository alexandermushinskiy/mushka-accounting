using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Products.Queries.SelectProduct;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Products.Queries;

public class SelectProductsQueryHandlerTests
{
    private readonly SelectProductsQueryHandler _handler;

    public SelectProductsQueryHandlerTests()
    {
        var now = DateTime.UtcNow;
        var beta = TestProducts.Create("Beta", ProductType.Socks, Guid.NewGuid(), new Sku("BETA"), new HosieryVariantDetails(new Size("M")), new Money(1));
        var alpha = TestProducts.Create("Alpha", ProductType.Socks, Guid.NewGuid(), new Sku("ALPHA"), new HosieryVariantDetails(new Size("M")), new Money(1));

        var betaStock = new StockItem(Guid.NewGuid(), new Sku("BETA"));
        betaStock.Receive(new Quantity(2));
        var alphaStock = new StockItem(Guid.NewGuid(), new Sku("ALPHA"));

        var productRepository = new Mock<IProductRepository>();
        productRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { beta, alpha });
        var stockRepository = new Mock<IStockItemRepository>();
        stockRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<StockItem, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { betaStock, alphaStock });

        _handler = new SelectProductsQueryHandler(productRepository.Object, stockRepository.Object);
    }

    [Fact]
    public async Task Handle_WhenInStock_ReturnsOnlyVariantsWithStock()
    {
        var actual = await _handler.Handle(new SelectProductsQuery(true), CancellationToken.None);

        var item = actual.Should().ContainSingle().Subject;
        item.Name.Should().Be("Beta");
        item.Quantity.Should().Be(2);
    }

    [Fact]
    public async Task Handle_WhenNotInStock_ReturnsAllVariantsOrderedByName()
    {
        var actual = await _handler.Handle(new SelectProductsQuery(false), CancellationToken.None);

        actual.Select(item => item.Name).Should().Equal("Alpha", "Beta");
    }
}
