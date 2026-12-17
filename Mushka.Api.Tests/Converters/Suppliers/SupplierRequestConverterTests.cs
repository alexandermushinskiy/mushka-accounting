using System;
using System.Linq;
using FluentAssertions;
using Mushka.Api.ClientModels.Supplier;
using Mushka.Api.Converters.Suppliers;
using Xunit;

namespace Mushka.Api.Tests.Converters.Suppliers;

public class SupplierRequestConverterTests
{
    private readonly SupplierRequestConverter _converter;

    public SupplierRequestConverterTests()
    {
        _converter = new SupplierRequestConverter();
    }

    [Fact]
    public void ToCreateCommand_MapsRequest()
    {
        var request = Request();

        var command = _converter.ToCreateCommand(request);

        command.Supplier.Name.Should().Be("Acme");
        command.Supplier.Address.Should().Be("Street");
        command.Supplier.Email.Should().Be("acme@example.com");
        command.Supplier.WebSite.Should().Be("https://acme.example");
        command.Supplier.Service.Should().Be("socks");
        command.Supplier.Notes.Should().Be("note");
        command.Supplier.ContactPersons.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Name = "Ann", Email = "ann@example.com", Phones = "123" });
        command.Supplier.PaymentCards.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { Number = "1111", Owner = "Ann" });
    }

    [Fact]
    public void ToUpdateCommand_UsesRouteId_AndMapsRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateSupplierRequestModel
        {
            Supplier = new SupplierRequestModel { Name = "Acme" },
            ContactPersons = Enumerable.Empty<ContactPersonRequestModel>()
        };

        var command = _converter.ToUpdateCommand(id, request);

        command.Id.Should().Be(id);
        command.Supplier.Name.Should().Be("Acme");
    }

    [Fact]
    public void ToCreateCommand_WhenCollectionsAreNull_ReturnsEmptyCollections()
    {
        var request = new CreateSupplierRequestModel
        {
            Supplier = new SupplierRequestModel { Name = "Acme" }
        };

        var command = _converter.ToCreateCommand(request);

        command.Supplier.ContactPersons.Should().BeEmpty();
        command.Supplier.PaymentCards.Should().BeEmpty();
    }

    private static CreateSupplierRequestModel Request() =>
        new CreateSupplierRequestModel
        {
            Supplier = new SupplierRequestModel
            {
                Name = "Acme",
                Address = "Street",
                Email = "acme@example.com",
                WebSite = "https://acme.example",
                Service = "socks",
                Notes = "note"
            },
            ContactPersons = new[]
            {
                new ContactPersonRequestModel
                {
                    Name = "Ann",
                    Email = "ann@example.com",
                    Phones = "123"
                }
            },
            PaymentCards = new[]
            {
                new PaymentCardRequestModel
                {
                    Number = "1111",
                    Owner = "Ann"
                }
            }
        };
}
