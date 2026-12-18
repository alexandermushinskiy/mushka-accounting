using System;
using FluentAssertions;
using Mushka.Api.ClientModels.Product;
using Mushka.Api.Converters.Products;
using Mushka.Application.Products.Commands;
using Mushka.Domain.Catalog.Products;
using Xunit;

namespace Mushka.Api.Tests.Converters.Products;

public class ProductRequestConverterTests
{
    private readonly ProductRequestConverter _converter = new ProductRequestConverter();

    [Fact]
    public void ToCreateCommand_Hosiery_MapsRequest()
    {
        var request = new CreateHosieryProductRequestModel
        {
            Name = "Socks",
            Description = "Warm",
            Type = ProductType.Socks,
            KnitType = KnitType.Terry,
            Height = 25,
            Sku = "SK-1",
            Size = "M",
            Price = 12
        };

        var command = _converter.ToCreateCommand(request);

        command.Should().Be(new CreateHosieryProductCommand("Socks", "Warm", ProductType.Socks, KnitType.Terry, 25, "SK-1", "M", 12m));
    }

    [Fact]
    public void ToUpdateCommand_Hosiery_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateHosieryProductRequestModel
        {
            Name = "Socks",
            KnitType = KnitType.Sport,
            Height = 30,
            Sku = "SK-1",
            Size = "L",
            Price = 15
        };

        var command = _converter.ToUpdateCommand(id, request);

        command.Should().Be(new UpdateHosieryProductCommand(id, "Socks", null, KnitType.Sport, 30, "SK-1", "L", 15m));
    }

    [Fact]
    public void ToCreateCommand_Accessory_MapsRequest()
    {
        var request = new CreateAccessoryProductRequestModel
        {
            Name = "Box",
            Description = "Gift",
            Type = ProductType.Packaging,
            Sku = "BOX-1",
            Price = 5
        };

        var command = _converter.ToCreateCommand(request);

        command.Should().Be(new CreateAccessoryProductCommand("Box", "Gift", ProductType.Packaging, "BOX-1", 5m));
    }

    [Fact]
    public void ToUpdateCommand_Accessory_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateAccessoryProductRequestModel
        {
            Name = "Box",
            Sku = "BOX-1",
            Price = 6
        };

        var command = _converter.ToUpdateCommand(id, request);

        command.Should().Be(new UpdateAccessoryProductCommand(id, "Box", null, "BOX-1", 6m));
    }
}
