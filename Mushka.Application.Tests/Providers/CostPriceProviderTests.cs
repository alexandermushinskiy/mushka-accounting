using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Providers;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Providers;

public class CostPriceProviderTests
{
    private static readonly Sku TestSku = new Sku("SK-1");

    private readonly Mock<ISupplyRepository> _supplyRepository;
    private readonly Mock<IStockItemRepository> _stockItemRepository;
    private readonly CostPriceProvider _provider;

    public CostPriceProviderTests()
    {
        _supplyRepository = new Mock<ISupplyRepository>();
        _stockItemRepository = new Mock<IStockItemRepository>();
        _provider = new CostPriceProvider(
             _supplyRepository.Object,
             _stockItemRepository.Object);
    }

    [Fact]
    public async Task CalculateAsync_OrdersSuppliesByReceivedDate_AndUsesStockLevel()
    {
        // 10 @ 1.2 (older) and 13 @ 1.5 received; 13 units are in stock -> the 10 older units are gone
        SetupSupplies(
            Supply(new DateTime(2024, 2, 1), 13, 1.5m),
            Supply(new DateTime(2024, 1, 1), 10, 1.2m));
        SetupStock(13);

        var actual = await _provider.CalculateAsync(TestSku, 1);

        actual.Should().Be(1.5m);
    }

    [Fact]
    public async Task CalculateAsync_WhenSkuHasNoStockItem_TreatsEverythingAsSold_AndReturnsZero()
    {
        SetupSupplies(Supply(new DateTime(2024, 1, 1), 10, 1.2m));
        _stockItemRepository
            .Setup(repository => repository.GetBySkuAsync(TestSku, It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var actual = await _provider.CalculateAsync(TestSku, 1);

        actual.Should().Be(0);
    }

    private void SetupSupplies(params Supply[] supplies) =>
        _supplyRepository
            .Setup(repository => repository.GetListAsync(It.IsAny<Expression<Func<Supply, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(supplies);

    private void SetupStock(int onHand)
    {
        var stockItem = new StockItem(Guid.NewGuid(), TestSku);
        stockItem.Receive(new Quantity(onHand));
        _stockItemRepository
            .Setup(repository => repository.GetBySkuAsync(TestSku, It.IsAny<CancellationToken>()))
            .ReturnsAsync(stockItem);
    }

    private static Supply Supply(DateTime receivedDate, int quantity, decimal costPrice) =>
        new Supply(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            receivedDate,
            receivedDate,
            PaymentMethod.Cash,
            new List<SupplyLine> { new SupplyLine(TestSku, new Quantity(quantity), new Money(costPrice), new Money(costPrice)) });
}