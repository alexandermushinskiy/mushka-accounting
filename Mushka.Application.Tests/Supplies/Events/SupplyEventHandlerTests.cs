using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Mushka.Application.Exceptions;
using Mushka.Application.Supplies.Events;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Procurement.Supplies.Events;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Application.Tests.Supplies.Events;

public class SupplyEventHandlerTests
{
    private readonly Mock<IStockItemRepository> _stockItemRepository;
    private readonly SupplyEventHandler _handler;

    public SupplyEventHandlerTests()
    {
        _stockItemRepository = new Mock<IStockItemRepository>();
        _handler = new SupplyEventHandler(_stockItemRepository.Object);
    }

    [Fact]
    public async Task Recorded_ReceivesEveryLineIntoStock()
    {
        var a = Stock("A", 0);
        var b = Stock("B", 5);

        await _handler.Handle(
            new SupplyRecorded(Guid.NewGuid(), Guid.NewGuid(), new[] { Snapshot("A", 4), Snapshot("B", 2) }),
            CancellationToken.None);

        a.OnHand.Value.Should().Be(4);
        b.OnHand.Value.Should().Be(7);
    }

    [Fact]
    public async Task Revised_AppliesOnlyTheDifference_PerSku()
    {
        var increased = Stock("INC", 10);
        var decreased = Stock("DEC", 10);
        var unchanged = Stock("SAME", 10);
        var added = Stock("NEW", 0);
        var removed = Stock("GONE", 10);

        await _handler.Handle(
            new SupplyRevised(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new[] { Snapshot("INC", 2), Snapshot("DEC", 5), Snapshot("SAME", 3), Snapshot("GONE", 4) },
                new[] { Snapshot("INC", 6), Snapshot("DEC", 3), Snapshot("SAME", 3), Snapshot("NEW", 7) }),
            CancellationToken.None);

        increased.OnHand.Value.Should().Be(14);
        decreased.OnHand.Value.Should().Be(8);
        unchanged.OnHand.Value.Should().Be(10);
        added.OnHand.Value.Should().Be(7);
        removed.OnHand.Value.Should().Be(6);
    }

    [Fact]
    public async Task Deleted_TakesEveryLineOutOfStock()
    {
        var a = Stock("A", 10);

        await _handler.Handle(
            new SupplyDeleted(Guid.NewGuid(), Guid.NewGuid(), new[] { Snapshot("A", 4) }),
            CancellationToken.None);

        a.OnHand.Value.Should().Be(6);
    }

    [Fact]
    public async Task Recorded_WhenStockItemIsMissing_CreatesItAndReceivesStock()
    {
        _stockItemRepository
            .Setup(repository => repository.GetBySkuAsync(It.IsAny<Sku>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(
            new SupplyRecorded(Guid.NewGuid(), Guid.NewGuid(), new[] { Snapshot("A", 1) }),
            CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    [Fact]
    public async Task Deleted_WhenStockItemIsMissing_ThrowsEntityNotFoundException()
    {
        _stockItemRepository
            .Setup(repository => repository.GetBySkuAsync(It.IsAny<Sku>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => null);

        var exception = await Record.ExceptionAsync(() => _handler.Handle(
            new SupplyDeleted(Guid.NewGuid(), Guid.NewGuid(), new[] { Snapshot("A", 1) }),
            CancellationToken.None).AsTask());

        exception.Should().BeOfType<EntityNotFoundException>();
    }

    private StockItem Stock(string sku, int onHand)
    {
        var item = new StockItem(Guid.NewGuid(), new Sku(sku));
        if (onHand > 0)
        {
            item.Receive(new Quantity(onHand));
        }

        _stockItemRepository
            .Setup(repository => repository.GetBySkuAsync(new Sku(sku), It.IsAny<CancellationToken>()))
            .ReturnsAsync(item);
        return item;
    }

    private static SupplyLineSnapshot Snapshot(string sku, int quantity) =>
        new SupplyLineSnapshot(new Sku(sku), new Quantity(quantity));
}
