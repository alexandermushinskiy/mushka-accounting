using System;
using FluentAssertions;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.Procurement.Suppliers;

public class SupplierValueObjectTests
{
    // ---- CardNumber ----

    [Theory]
    [InlineData("4111111111111")]       // 13 digits
    [InlineData("4111111111111111")]    // 16 digits
    [InlineData("4111111111111111111")] // 19 digits
    public void CardNumber_WithValidDigitCount_StoresValue(string value)
    {
        new CardNumber(value).Value.Should().Be(value);
    }

    [Theory]
    [InlineData("411111111111")]         // 12 digits
    [InlineData("41111111111111111111")] // 20 digits
    [InlineData("abcdefghijklmnop")]
    public void CardNumber_WithInvalidDigitCount_ThrowsBusinessRule(string value)
    {
        Action act = () => new CardNumber(value);

        act.ShouldThrowBusinessRule();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CardNumber_WithBlankValue_ThrowsValidation(string? value)
    {
        Action act = () => new CardNumber(value!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void CardNumber_Masked_ShowsOnlyLastFourDigits()
    {
        var number = new CardNumber("4111111111111234");

        number.Masked.Should().Be("•••• 1234");
        number.ToString().Should().Be("•••• 1234");
    }

    [Fact]
    public void CardNumber_Equality_IsByValue()
    {
        new CardNumber("4111111111111111").Should().Be(new CardNumber("4111111111111111"));
        new CardNumber("4111111111111111").Should().NotBe(new CardNumber("4111111111111112"));
    }

    /// <summary>
    /// Suspected domain bug: Value is documented as "digits only" and validation counts only the digits,
    /// but the raw input is stored. "4111 1111 1111 1111" and "4111111111111111" become different cards,
    /// so the supplier's one-entry-per-number rule can be bypassed with spaces or dashes.
    /// </summary>
    [Fact]
    public void CardNumber_TypedWithSeparators_IsStoredAsDigitsOnly()
    {
        var number = new CardNumber("4111 1111-1111 1111");

        number.Value.Should().Be("4111111111111111");
        number.Should().Be(new CardNumber("4111111111111111"));
    }

    // ---- ContactPerson ----

    [Fact]
    public void ContactPerson_TrimsValues()
    {
        var contact = new ContactPerson(" Olena ", " olena@mail.ua ", " +380501234567 ");

        contact.Name.Should().Be("Olena");
        contact.Email.Should().Be("olena@mail.ua");
        contact.Phones.Should().Be("+380501234567");
    }

    [Fact]
    public void ContactPerson_AllowsMissingEmailAndPhones()
    {
        var contact = new ContactPerson("Olena", null, null);

        contact.Email.Should().BeNull();
        contact.Phones.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void ContactPerson_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => new ContactPerson(name!, null, null);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void ContactPerson_Equality_IsByAllFields()
    {
        new ContactPerson("A", "a@a.ua", "1").Should().Be(new ContactPerson(" A ", "a@a.ua", "1"));
        new ContactPerson("A", "a@a.ua", "1").Should().NotBe(new ContactPerson("A", "a@a.ua", "2"));
    }

    // ---- PaymentCard ----

    [Fact]
    public void PaymentCard_TrimsOwner()
    {
        var card = new PaymentCard(new CardNumber("4111111111111111"), " Ivan Petrenko ");

        card.Owner.Should().Be("Ivan Petrenko");
        card.Number.Value.Should().Be("4111111111111111");
    }

    [Fact]
    public void PaymentCard_WithNullNumber_ThrowsValidation()
    {
        Action act = () => new PaymentCard(null!, "Ivan");

        act.ShouldThrowValidation();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void PaymentCard_WithBlankOwner_ThrowsValidation(string? owner)
    {
        Action act = () => new PaymentCard(new CardNumber("4111111111111111"), owner!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void PaymentCard_Equality_IsByNumberAndOwner()
    {
        var number = new CardNumber("4111111111111111");

        new PaymentCard(number, "Ivan").Should().Be(new PaymentCard(number, "Ivan"));
        new PaymentCard(number, "Ivan").Should().NotBe(new PaymentCard(number, "Petro"));
    }
}
