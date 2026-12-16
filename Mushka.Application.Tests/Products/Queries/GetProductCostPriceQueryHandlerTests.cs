using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Products.Queries.GetCostPrice;
using Mushka.Application.Providers;
using Mushka.Application.Exceptions;
using Mushka.Domain.Catalog.Products;
using Xunit;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Tests.Products.Queries;

public class GetProductCostPriceQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly Mock<ICostPriceProvider> _costPriceProvider;
    private readonly GetProductCostPriceQueryHandler _handler;

    public GetProductCostPriceQueryHandlerTests()
    {
        _repository = new Mock<IProductRepository>();
        _costPriceProvider = new Mock<ICostPriceProvider>();
        _handler = new GetProductCostPriceQueryHandler(_repository.Object, _costPriceProvider.Object);
    }

    [Fact]
    public async Task Handle_WhenVariantIsMissing_ThrowsEntityNotFoundException()
    {
        _repository
            .Setup(repository => repository.SkuExistsAsync(new Sku("PC-1"), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var exception = await Record.ExceptionAsync(() =>
            _handler.Handle(new GetProductCostPriceQuery("PC-1", 2), CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>()
            .Which.Code.Should().Be("productNotFound");
        _costPriceProvider.Verify(
            provider => provider.CalculateAsync(It.IsAny<Sku>(), It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ReturnsCalculatedCostPrice()
    {
        _repository
            .Setup(repository => repository.SkuExistsAsync(new Sku("PC-1"), It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _costPriceProvider
            .Setup(provider => provider.CalculateAsync(new Sku("PC-1"), 3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(4.5m);

        var actual = await _handler.Handle(new GetProductCostPriceQuery("PC-1", 3), CancellationToken.None);

        actual.CostPrice.Should().Be(4.5m);
    }
}
