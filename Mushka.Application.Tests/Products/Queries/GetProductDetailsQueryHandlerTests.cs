using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Products.Queries.GetProductDetails;
using Mushka.Application.Exceptions;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Products.Queries;

public class GetProductDetailsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly GetProductDetailsQueryHandler _handler;

    public GetProductDetailsQueryHandlerTests()
    {
        _repository = new Mock<IProductRepository>();
        _handler = new GetProductDetailsQueryHandler(_repository.Object);
    }

    [Fact]
    public async Task Handle_WhenProductIsMissing_ThrowsEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(repository => repository.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(new GetProductDetailsQuery(id), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Handle_ReturnsConvertedReadModel()
    {
        var product = TestProducts.Create("Socks", ProductType.Socks, new Sku("SK-1"), null, new Money(1));
        var readModel = new ProductDetailsReadModel(
            product.Id, "Socks", null, "Socks", true, false,
            new[] { new ProductVariantReadModel(product.Variants.Single().Id, "SK-1", "M", 1m, true, false) });
        _repository
            .Setup(repository => repository.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var actual = await _handler.Handle(new GetProductDetailsQuery(product.Id), CancellationToken.None);

        actual.Should().BeEquivalentTo(readModel);
    }
}
