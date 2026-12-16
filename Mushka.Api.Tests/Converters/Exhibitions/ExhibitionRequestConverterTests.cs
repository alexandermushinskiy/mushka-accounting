using System;
using FluentAssertions;
using Mushka.Api.ClientModels.Exhibition;
using Mushka.Api.Converters.Exhibitions;
using Mushka.Application.Exhibitions.Commands;
using Mushka.Domain.SharedKernel.ValueObjects;
using Xunit;

namespace Mushka.Api.Tests.Converters.Exhibitions;

public class ExhibitionRequestConverterTests
{
    private readonly ExhibitionRequestConverter _converter = new ExhibitionRequestConverter();

    [Fact]
    public void ToCreateCommand_MapsRequest()
    {
        var sku = "SKU-1";
        var request = Request(sku);

        var command = _converter.ToCreateCommand(request);

        command.Exhibition.Name.Should().Be("Fair");
        command.Exhibition.FromDate.Should().Be(new DateOnly(2024, 6, 1));
        command.Exhibition.ToDate.Should().Be(new DateOnly(2024, 6, 3));
        command.Exhibition.City.Should().Be("Kyiv");
        command.Exhibition.ParticipationCost.Should().Be(new PaymentData(100, PaymentMethod.Cash));
        command.Exhibition.AccommodationCost.Should().Be(new PaymentData(40, PaymentMethod.TransferToCard));
        command.Exhibition.FareCost.Should().BeNull();
        command.Exhibition.Profit.Should().Be(80);
        command.Exhibition.Notes.Should().Be("note");
        command.Exhibition.Lines.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Sku = sku, Quantity = 3, UnitPrice = 12m, CostPrice = 6m });
    }

    [Fact]
    public void ToUpdateCommand_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = Request("SKU-1");

        var command = _converter.ToUpdateCommand(id, request);

        command.Id.Should().Be(id);
        command.Exhibition.Name.Should().Be("Fair");
        command.Exhibition.Lines.Should().ContainSingle();
    }

    [Fact]
    public void ToCreateCommand_WhenLinesAreNull_ReturnsEmptyLines()
    {
        var request = Request("SKU-1");
        request.Lines = null;

        var command = _converter.ToCreateCommand(request);

        command.Exhibition.Lines.Should().BeEmpty();
    }

    private static ExhibitionRequestModel Request(string sku) =>
        new ExhibitionRequestModel
        {
            Name = "Fair",
            FromDate = new DateOnly(2024, 6, 1),
            ToDate = new DateOnly(2024, 6, 3),
            City = "Kyiv",
            ParticipationCost = new PaymentRequestModel { Amount = 100, Method = PaymentMethod.Cash },
            AccommodationCost = new PaymentRequestModel { Amount = 40, Method = PaymentMethod.TransferToCard },
            Profit = 80,
            Notes = "note",
            Lines = new[]
            {
                new ExhibitionLineRequestModel
                {
                    Sku = sku,
                    Quantity = 3,
                    UnitPrice = 12,
                    CostPrice = 6
                }
            }
        };
}
