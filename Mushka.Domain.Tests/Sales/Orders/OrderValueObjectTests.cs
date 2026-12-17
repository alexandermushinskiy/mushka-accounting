using System;
using System.Globalization;
using FluentAssertions;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Sales.Orders;

public class OrderValueObjectTests
{
    // ---- OrderNumber ----

    [Fact]
    public void OrderNumber_TrimsAndUpperCases()
    {
        var number = new OrderNumber("  ord-15 ");

        number.Value.Should().Be("ORD-15");
        number.ToString().Should().Be("ORD-15");
        number.Should().Be(new OrderNumber("ORD-15"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void OrderNumber_WithBlankValue_ThrowsValidation(string? value)
    {
        Action act = () => new OrderNumber(value!);

        act.ShouldThrowValidation();
    }

    // ---- Discount ----

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(100)]
    public void Discount_WithinRange_StoresPercent(int percent)
    {
        new Discount(percent).Percent.Should().Be(percent);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Discount_OutOfRange_ThrowsValidation(int percent)
    {
        Action act = () => new Discount(percent);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(0, "100", "100")]
    [InlineData(10, "33.33", "30.00")]  // 29.997 rounds to 30.00
    [InlineData(15, "10.10", "8.59")]   // 8.585 rounds away from zero
    [InlineData(100, "99.99", "0")]
    public void Discount_ApplyTo_ReducesAmountAndRounds(int percent, string amount, string expected)
    {
        var result = new Discount(percent).ApplyTo(Uah(Parse(amount)));

        result.Value.Should().Be(Parse(expected));
    }

    [Fact]
    public void Discount_None_IsZeroPercent_AndEqualityIsByPercent()
    {
        Discount.None.Percent.Should().Be(0);
        new Discount(5).Should().Be(new Discount(5));
        new Discount(5).Should().NotBe(new Discount(6));
    }

    // ---- EmailAddress ----

    [Fact]
    public void EmailAddress_TrimsAndLowerCases()
    {
        var email = new EmailAddress("  Anna@Mail.UA ");

        email.Value.Should().Be("anna@mail.ua");
        email.ToString().Should().Be("anna@mail.ua");
        email.Should().Be(new EmailAddress("anna@mail.ua"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void EmailAddress_WithBlankValue_ThrowsValidation(string? value)
    {
        Action act = () => new EmailAddress(value!);

        act.ShouldThrowValidation();
    }

    // ---- PersonName ----

    [Fact]
    public void PersonName_TrimsParts_AndBuildsFullName()
    {
        var name = new PersonName(" Anna ", " Shevchenko ");

        name.FirstName.Should().Be("Anna");
        name.LastName.Should().Be("Shevchenko");
        name.FullName.Should().Be("Anna Shevchenko");
        name.ToString().Should().Be("Anna Shevchenko");
    }

    [Fact]
    public void PersonName_Equality_IgnoresCase()
    {
        new PersonName("anna", "SHEVCHENKO").Should().Be(new PersonName("Anna", "Shevchenko"));
        new PersonName("Anna", "Shevchenko").Should().NotBe(new PersonName("Anna", "Franko"));
    }

    [Theory]
    [InlineData(null, "Last")]
    [InlineData(" ", "Last")]
    [InlineData("First", null)]
    [InlineData("First", "")]
    public void PersonName_WithBlankPart_ThrowsValidation(string? first, string? last)
    {
        Action act = () => new PersonName(first!, last!);

        act.ShouldThrowValidation();
    }

    // ---- PhoneNumber ----

    [Theory]
    [InlineData("0501234567", "+380501234567")]
    [InlineData("050 123-45-67", "+380501234567")]
    [InlineData("(050) 123 45 67", "+380501234567")]
    [InlineData("380501234567", "+380501234567")]
    [InlineData("+380501234567", "+380501234567")]
    [InlineData("+38 (050) 123-45-67", "+380501234567")]
    [InlineData("80501234567", "+380501234567")]
    [InlineData("4915731596291", "+4915731596291")]
    [InlineData("+4915731596291", "+4915731596291")]
    [InlineData("1234567", "1234567")]
    [InlineData("01234567890", "01234567890")]
    public void PhoneNumber_NormalizesToCanonicalForm(string input, string expected)
    {
        new PhoneNumber(input).Value.Should().Be(expected);
    }

    [Theory]
    [InlineData("123456")]            // 6 digits
    [InlineData("1234567890123456")]  // 16 digits
    [InlineData("call me")]
    public void PhoneNumber_WithWrongDigitCount_ThrowsValidation(string input)
    {
        Action act = () => new PhoneNumber(input);

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void PhoneNumber_WithBlankValue_ThrowsValidation(string? input)
    {
        Action act = () => new PhoneNumber(input!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void PhoneNumber_SameNumberTypedDifferently_IsEqual()
    {
        new PhoneNumber("050 123-45-67").Should().Be(new PhoneNumber("+380501234567"));
        new PhoneNumber("050 123-45-67").ToString().Should().Be("+380501234567");
    }

    // ---- CustomerInfo ----

    [Fact]
    public void CustomerInfo_StoresParts_AndExposesFullName()
    {
        var email = new EmailAddress("a@a.ua");

        var customer = new CustomerInfo(new PersonName("Anna", "Shevchenko"), new PhoneNumber("0501234567"), email);

        customer.FullName.Should().Be("Anna Shevchenko");
        customer.Phone.Value.Should().Be("+380501234567");
        customer.Email.Should().Be(email);
    }

    [Fact]
    public void CustomerInfo_WithNullRequiredPart_ThrowsValidation()
    {
        Action name = () => new CustomerInfo(null!, new PhoneNumber("0501234567"));
        Action phone = () => new CustomerInfo(new PersonName("A", "B"), null!);

        name.ShouldThrowValidation();
        phone.ShouldThrowValidation();
    }

    [Fact]
    public void CustomerInfo_Equality_IsByNamePhoneAndEmail()
    {
        var a = new CustomerInfo(new PersonName("anna", "s"), new PhoneNumber("0501234567"));
        var b = new CustomerInfo(new PersonName("Anna", "S"), new PhoneNumber("+380501234567"));
        var c = new CustomerInfo(new PersonName("Anna", "S"), new PhoneNumber("+380501234567"), new EmailAddress("a@a.ua"));

        a.Should().Be(b);
        a.Should().NotBe(c);
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
