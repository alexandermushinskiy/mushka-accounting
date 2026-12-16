using System;
using System.Globalization;
using FluentAssertions;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Sales.CorporateOrders;

public class CorporateOrderValueObjectTests
{
    // ---- TaxRate ----

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(100, false)]
    public void TaxRate_WithinRange_StoresPercent(int percent, bool isNone)
    {
        var tax = new TaxRate(percent);

        tax.Percent.Should().Be(percent);
        tax.IsNone.Should().Be(isNone);
        tax.ToString().Should().Be($"{percent}%");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void TaxRate_OutOfRange_ThrowsValidation(int percent)
    {
        Action act = () => new TaxRate(percent);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(20, "100", "20")]
    [InlineData(7, "10.10", "0.71")]  // 0.707 rounds to 0.71
    [InlineData(5, "0.10", "0.01")]   // 0.005 rounds away from zero
    [InlineData(0, "999.99", "0")]
    public void TaxRate_AmountOn_ReturnsRoundedTax(int percent, string net, string expected)
    {
        new TaxRate(percent).AmountOn(Uah(Parse(net))).Value.Should().Be(Parse(expected));
    }

    [Fact]
    public void TaxRate_Equality_IsByPercent()
    {
        TaxRate.None.Should().Be(new TaxRate(0));
        new TaxRate(20).Should().NotBe(new TaxRate(10));
    }

    // ---- CorporateClient ----

    [Fact]
    public void CorporateClient_StoresValues()
    {
        var client = new CorporateClient("Acme", "Petro", "p@acme.ua", "050");

        client.CompanyName.Should().Be("Acme");
        client.ContactPerson.Should().Be("Petro");
        client.Email.Should().Be("p@acme.ua");
        client.Phone.Should().Be("050");
        client.ToString().Should().Be("Acme");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CorporateClient_WithBlankCompanyName_ThrowsValidation(string? companyName)
    {
        Action act = () => new CorporateClient(companyName!, null, null, null);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void CorporateClient_Equality_IsByAllFields()
    {
        new CorporateClient("Acme", null, null, null).Should().Be(new CorporateClient("Acme", null, null, null));
        new CorporateClient("Acme", null, null, null).Should().NotBe(new CorporateClient("Acme", "Petro", null, null));
    }

    // ---- CorporateOrderLine ----

    [Fact]
    public void CorporateOrderLine_TrimsName_AndCalculatesTotals()
    {
        var line = new CorporateOrderLine("  Logo socks ", Units(4), Uah(12.5m), Uah(5m));

        line.Name.Should().Be("Logo socks");
        line.Total.Value.Should().Be(50m);
        line.CostTotal.Value.Should().Be(20m);
    }

    [Fact]
    public void CorporateOrderLine_WithInvalidPart_ThrowsValidation()
    {
        Action name = () => new CorporateOrderLine(" ", Units(1), Uah(1m), Uah(1m));
        Action quantity = () => new CorporateOrderLine("A", null!, Uah(1m), Uah(1m));
        Action unitPrice = () => new CorporateOrderLine("A", Units(1), null!, Uah(1m));
        Action costPrice = () => new CorporateOrderLine("A", Units(1), Uah(1m), null!);

        name.ShouldThrowValidation();
        quantity.ShouldThrowValidation();
        unitPrice.ShouldThrowValidation();
        costPrice.ShouldThrowValidation();
    }

    [Fact]
    public void CorporateOrderLine_Equality_IsByAllFields()
    {
        new CorporateOrderLine("A", Units(1), Uah(2m), Uah(1m)).Should().Be(new CorporateOrderLine(" A ", Units(1), Uah(2m), Uah(1m)));
        new CorporateOrderLine("A", Units(1), Uah(2m), Uah(1m)).Should().NotBe(new CorporateOrderLine("A", Units(1), Uah(3m), Uah(1m)));
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
