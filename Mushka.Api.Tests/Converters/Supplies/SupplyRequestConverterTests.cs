using System;
using FluentAssertions;
using Mushka.Api.ClientModels.Supply;
using Mushka.Api.Converters.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Api.Tests.Converters.Supplies;

public class SupplyRequestConverterTests
{
    private readonly SupplyRequestConverter _converter = new SupplyRequestConverter();

    [Fact]
    public void ToCreateCommand_MapsRequest()
    {
        var supplierId = Guid.NewGuid();
        var requestDate = new DateTime(2024, 6, 1);
        var receivedDate = new DateTime(2024, 6, 2);
        var request = Request(supplierId, requestDate, receivedDate);

        var command = _converter.ToCreateCommand(request);

        command.Supply.SupplierId.Should().Be(supplierId);
        command.Supply.RequestDate.Should().Be(requestDate);
        command.Supply.ReceivedDate.Should().Be(receivedDate);
        command.Supply.Description.Should().Be("winter");
        command.Supply.Prepayment.Should().Be(10);
        command.Supply.PrepaymentMethod.Should().Be(PaymentMethod.Cash);
        command.Supply.CostMethod.Should().Be(PaymentMethod.LiqPay);
        command.Supply.DeliveryCost.Should().Be(3);
        command.Supply.DeliveryCostMethod.Should().Be(PaymentMethod.TransferToCard);
        command.Supply.BankFee.Should().Be(1);
        command.Supply.Notes.Should().Be("note");
        command.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Sku = "SK-1", Quantity = 4, UnitPrice = 5m, CostPrice = 6m });
    }

    [Fact]
    public void ToUpdateCommand_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = Request(Guid.NewGuid(), DateTime.UtcNow, DateTime.UtcNow);

        var command = _converter.ToUpdateCommand(id, request);

        command.Id.Should().Be(id);
        command.Supply.Description.Should().Be("winter");
        command.Lines.Should().ContainSingle();
    }

    [Fact]
    public void ToCreateCommand_WhenProductsAreNull_ReturnsEmptyLines()
    {
        var request = new SupplyRequestModel
        {
            Description = "winter",
            RequestDate = DateTime.UtcNow,
            ReceivedDate = DateTime.UtcNow
        };

        var command = _converter.ToCreateCommand(request);

        command.Lines.Should().BeEmpty();
    }

    private static SupplyRequestModel Request(Guid supplierId, DateTime requestDate, DateTime receivedDate) =>
        new SupplyRequestModel
        {
            SupplierId = supplierId,
            RequestDate = requestDate,
            ReceivedDate = receivedDate,
            Description = "winter",
            Prepayment = 10,
            PrepaymentMethod = PaymentMethod.Cash,
            CostMethod = PaymentMethod.LiqPay,
            DeliveryCost = 3,
            DeliveryCostMethod = PaymentMethod.TransferToCard,
            BankFee = 1,
            Notes = "note",
            Products = new[]
            {
                new SupplyProductRequestModel
                {
                    Sku = "SK-1",
                    Quantity = 4,
                    UnitPrice = 5,
                    CostPrice = 6
                }
            }
        };
}
