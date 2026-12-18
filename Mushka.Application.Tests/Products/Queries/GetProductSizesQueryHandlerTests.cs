using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Products.Queries.GetSizes;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Products.Queries;

public class GetProductSizesQueryHandlerTests
{
    private readonly Mock<IProductRepository> _productRepository;
    private readonly GetProductSizesQueryHandler _handler;

    public GetProductSizesQueryHandlerTests()
    {
        _productRepository = new Mock<IProductRepository>();
        _handler = new GetProductSizesQueryHandler(_productRepository.Object);
    }

    [Fact]
    public async Task Handle_ReturnsDistinctSizesOrderedByLabel_IgnoresVariantsWithoutSize()
    {
        var now = DateTime.UtcNow;
        var socks = TestProducts.Create("Socks", ProductType.Socks, Guid.NewGuid(), new Sku("S-L"), new HosieryVariantDetails(new Size("L")), new Money(1));
        ((HosieryProduct)socks).AddVariant(Guid.NewGuid(), new Sku("S-M"), new HosieryVariantDetails(new Size("M")), new Money(1));
        var tights = TestProducts.Create("Tights", ProductType.Stockings, Guid.NewGuid(), new Sku("T-M"), new HosieryVariantDetails(new Size("M")), new Money(1));
        var box = TestProducts.Create("Box", ProductType.Packaging, Guid.NewGuid(), new Sku("B-1"), null, new Money(1));

        _productRepository
            .Setup(mock => mock.GetListAsync(It.IsAny<Expression<Func<Product, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { socks, tights, box });
        
        var actual = await _handler.Handle(new GetProductSizesQuery(), CancellationToken.None);

        actual.Select(item => item.Name).Should().Equal("L", "M");
    }
}
