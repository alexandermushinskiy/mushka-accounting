using System;
using FluentAssertions;
using Mushka.Application.Suppliers.Converters;
using Mushka.Domain.Procurement.Suppliers;
using Xunit;

namespace Mushka.Application.Tests.Suppliers.Converters;

public class SupplierDetailsConverterTests
{
    private readonly SupplierDetailsConverter _converter;

    public SupplierDetailsConverterTests()
    {
        _converter = new SupplierDetailsConverter();
    }

    [Fact]
    public void ToReadModel_MapsSupplierAndChildren()
    {
        var supplierId = Guid.NewGuid();
        var supplier = new Supplier(
            supplierId, "Acme", "Street", "acme@example.com", "https://acme.example", "socks", "note", DateTime.UtcNow,
            new[] { new ContactPerson("Ann", "ann@example.com", "123") },
            new[] { new PaymentCard(new CardNumber("4111111111111111"), "Ann") });

        var readModel = _converter.ToReadModel(supplier, 2);

        readModel.Id.Should().Be(supplierId);
        readModel.Name.Should().Be("Acme");
        readModel.Address.Should().Be("Street");
        readModel.Email.Should().Be("acme@example.com");
        readModel.WebSite.Should().Be("https://acme.example");
        readModel.Notes.Should().Be("note");
        readModel.Service.Should().Be("socks");
        readModel.SuppliesCount.Should().Be(2);
        readModel.ContactPersons.Should().ContainSingle(person =>
            person.Name == "Ann" && person.Email == "ann@example.com" && person.Phones == "123");
        readModel.PaymentCards.Should().ContainSingle(card =>
            card.Number == "4111111111111111" && card.Owner == "Ann");
    }
}
