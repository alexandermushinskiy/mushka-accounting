using System;
using System.Linq;
using FluentAssertions;
using Mushka.Domain.Inventory.StockItems;
using Mushka.Domain.Inventory.StockItems.Events;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Inventory.StockItems;

public class StockItemTests
{
    private static readonly Sku Sku = SkuOf("SOCK-M");

    [Fact]
    public void Ctor_StartsWithNothingOnHand()
    {
        var id = Guid.NewGuid();

        var item = new StockItem(id, Sku);

        item.Id.Should().Be(id);
        item.Sku.Should().Be(Sku);
        item.OnHand.Should().Be(Quantity.Zero);
        item.IsOversold.Should().BeFalse();
        item.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Ctor_WithNullSku_ThrowsValidation()
    {
        Action act = () => new StockItem(Guid.NewGuid(), null!);

        act.ShouldThrowValidation();
    }

    // ---- Receive ----

    [Fact]
    public void Receive_AddsToOnHand_AndRaisesStockReceived()
    {
        var item = new StockItem(Guid.NewGuid(), Sku);

        item.Receive(Units(5));
        item.Receive(Units(3));

        item.OnHand.Value.Should().Be(8);
        item.DomainEvents.Should().HaveCount(2).And.AllBeOfType<StockReceived>();
        var last = (StockReceived)item.DomainEvents.Last();
        last.Sku.Should().Be(Sku);
        last.Quantity.Value.Should().Be(3);
    }

    [Fact]
    public void Receive_ZeroQuantity_ThrowsBusinessRule()
    {
        var item = new StockItem(Guid.NewGuid(), Sku);

        Action act = () => item.Receive(Quantity.Zero);

        act.ShouldThrowBusinessRule();
        item.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Receive_NullQuantity_ThrowsValidation()
    {
        var item = new StockItem(Guid.NewGuid(), Sku);

        Action act = () => item.Receive(null!);

        act.ShouldThrowValidation();
    }

    // ---- Sell ----

    [Fact]
    public void Sell_AboveReorderLevel_DecreasesOnHand_AndRaisesOnlyStockShipped()
    {
        var item = StockOf(20);

        item.Sell(Units(5));

        item.OnHand.Value.Should().Be(15);
        var shipped = item.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<StockShipped>().Subject;
        shipped.Sku.Should().Be(Sku);
        shipped.Quantity.Value.Should().Be(5);
    }

    [Theory]
    [InlineData(9, 11, false)]
    [InlineData(10, 10, true)]
    [InlineData(19, 1, true)]
    [InlineData(20, 0, true)]
    public void Sell_RaisesLowStockReached_WhenOnHandFallsToReorderLevelOrBelow(int sold, int left, bool expectLowStock)
    {
        var item = StockOf(20);

        item.Sell(Units(sold));

        item.OnHand.Value.Should().Be(left);
        var lowStock = item.DomainEvents.OfType<LowStockReached>().ToList();
        if (expectLowStock)
        {
            lowStock.Should().ContainSingle();
            lowStock[0].Sku.Should().Be(Sku);
            lowStock[0].Quantity.Value.Should().Be(left);
        }
        else
        {
            lowStock.Should().BeEmpty();
        }
    }

    [Fact]
    public void Sell_MoreThanOnHand_ThrowsBusinessRule_AndChangesNothing()
    {
        var item = StockOf(3);

        Action act = () => item.Sell(Units(4));

        act.ShouldThrowBusinessRule();
        item.OnHand.Value.Should().Be(3);
        item.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Sell_ZeroQuantity_ThrowsBusinessRule()
    {
        var item = StockOf(3);

        Action act = () => item.Sell(Quantity.Zero);

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Sell_NullQuantity_ThrowsValidation()
    {
        var item = StockOf(3);

        Action act = () => item.Sell(null!);

        act.ShouldThrowValidation();
    }

    // ---- ReverseReceipt ----

    [Fact]
    public void ReverseReceipt_DecreasesOnHand_AndRaisesOnlyStockReceiptReversed()
    {
        var item = StockOf(5);

        item.ReverseReceipt(Units(5));

        item.OnHand.Value.Should().Be(0);
        var reversed = item.DomainEvents.Should().ContainSingle().Which.Should().BeOfType<StockReceiptReversed>().Subject;
        reversed.Sku.Should().Be(Sku);
        reversed.Quantity.Value.Should().Be(5);
    }

    [Fact]
    public void ReverseReceipt_MoreThanOnHand_ThrowsBusinessRule_AndChangesNothing()
    {
        var item = StockOf(2);

        Action act = () => item.ReverseReceipt(Units(3));

        act.ShouldThrowBusinessRule();
        item.OnHand.Value.Should().Be(2);
        item.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void ReverseReceipt_ZeroQuantity_ThrowsBusinessRule()
    {
        var item = StockOf(2);

        Action act = () => item.ReverseReceipt(Quantity.Zero);

        act.ShouldThrowBusinessRule();
    }

    // ---- Return ----

    [Fact]
    public void Return_AddsToOnHand_WithoutEvents()
    {
        var item = StockOf(2);

        item.Return(Units(3));

        item.OnHand.Value.Should().Be(5);
        item.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Return_ZeroQuantity_ThrowsBusinessRule()
    {
        var item = StockOf(2);

        Action act = () => item.Return(Quantity.Zero);

        act.ShouldThrowBusinessRule();
    }

    private static StockItem StockOf(int onHand)
    {
        var item = new StockItem(Guid.NewGuid(), Sku);
        item.Receive(Units(onHand));
        item.ClearDomainEvents();
        return item;
    }
}
