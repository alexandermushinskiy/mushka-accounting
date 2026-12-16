using System;
using FluentAssertions;
using Mushka.Api.ClientModels.Product;
using Mushka.Api.Converters.Products;
using Mushka.Domain.Catalog.Products;
using Xunit;

namespace Mushka.Api.Tests.Converters.Products;

public class ProductRequestConverterTests
{
    private readonly ProductRequestConverter _converter = new ProductRequestConverter();

    [Fact]
    public void ToCreateCommand_MapsRequest()
    {
        var request = new CreateProductRequestModel
        {
            Name = "Socks",
            Description = "Warm",
            Type = ProductType.Socks,
            Sku = "SK-1",
            Price = 12,
            Size = "M"
        };

        var command = _converter.ToCreateCommand(request);

        command.Should().BeEquivalentTo(new
        {
            Name = "Socks",
            Description = "Warm",
            Type = ProductType.Socks,
            Sku = "SK-1",
            Price = 12m,
            Size = "M"
        });
    }

    [Fact]
    public void ToUpdateCommand_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateProductRequestModel
        {
            Name = "Socks",
            Sku = "SK-1"
        };

        var command = _converter.ToUpdateCommand(id, request);

        command.Id.Should().Be(id);
        command.Name.Should().Be("Socks");
        command.Sku.Should().Be("SK-1");
        command.Size.Should().BeNull();
    }
}
