using System;
using FluentAssertions;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Procurement.Suppliers;

public class SupplierTests
{
    private static readonly ContactPerson Olena = new("Olena", "olena@mail.ua", "050");
    private static readonly ContactPerson Ivan = new("Ivan", null, "067");
    private static readonly PaymentCard CardA = new(new CardNumber("4111111111111111"), "Olena");
    private static readonly PaymentCard CardB = new(new CardNumber("5500000000000004"), "Ivan");

    [Fact]
    public void Ctor_WithValidData_SetsPropertiesAndTrimsText()
    {
        var id = Guid.NewGuid();

        var supplier = new Supplier(
            id, "  Yarn Co  ", " Kyiv ", " info@yarn.ua ", " yarn.ua ", " Yarn ", " good ", SomeDate,
            [Olena], [CardA]);

        supplier.Id.Should().Be(id);
        supplier.Name.Should().Be("Yarn Co");
        supplier.Address.Should().Be("Kyiv");
        supplier.Email.Should().Be("info@yarn.ua");
        supplier.WebSite.Should().Be("yarn.ua");
        supplier.Service.Should().Be("Yarn");
        supplier.Notes.Should().Be("good");
        supplier.CreatedOn.Should().Be(SomeDate);
        supplier.ContactPersons.Should().Equal(Olena);
        supplier.PaymentCards.Should().Equal(CardA);
    }

    [Fact]
    public void Ctor_DropsDuplicateContacts()
    {
        var supplier = NewSupplier(contacts: [Olena, new ContactPerson("Olena", "olena@mail.ua", "050"), Ivan]);

        supplier.ContactPersons.Should().Equal(Olena, Ivan);
    }

    [Fact]
    public void Ctor_WithTheSameCardNumberTwice_ThrowsBusinessRule()
    {
        var sameNumberOtherOwner = new PaymentCard(new CardNumber("4111111111111111"), "Somebody else");

        Action act = () => NewSupplier(cards: [CardA, sameNumberOtherOwner]);

        act.ShouldThrowBusinessRule();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Ctor_WithBlankName_ThrowsValidation(string? name)
    {
        Action act = () => new Supplier(Guid.NewGuid(), name!, null, null, null, null, null, SomeDate, [], []);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithNullContacts_ThrowsValidation()
    {
        Action act = () => new Supplier(Guid.NewGuid(), "Yarn", null, null, null, null, null, SomeDate, null!, []);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithNullCards_ThrowsValidation()
    {
        Action act = () => new Supplier(Guid.NewGuid(), "Yarn", null, null, null, null, null, SomeDate, [], null!);

        act.ShouldThrowValidation();
    }

    // ---- Update ----

    [Fact]
    public void Update_ReplacesDetailsAndLists()
    {
        var supplier = NewSupplier(contacts: [Olena], cards: [CardA]);

        supplier.Update(" Wool Co ", "Lviv", "w@w.ua", "w.ua", "Wool", "n", [Ivan], [CardB]);

        supplier.Name.Should().Be("Wool Co");
        supplier.Address.Should().Be("Lviv");
        supplier.Email.Should().Be("w@w.ua");
        supplier.WebSite.Should().Be("w.ua");
        supplier.Service.Should().Be("Wool");
        supplier.Notes.Should().Be("n");
        supplier.ContactPersons.Should().Equal(Ivan);
        supplier.PaymentCards.Should().Equal(CardB);
    }

    /// <summary>
    /// Suspected domain bug: the constructor trims Address, Email, WebSite, Service and Notes,
    /// but Update stores them as given, so the same input is saved differently on create and on edit.
    /// </summary>
    [Fact]
    public void Update_TrimsOptionalText_LikeTheConstructor()
    {
        var supplier = NewSupplier();

        supplier.Update("Yarn", " Kyiv ", " info@yarn.ua ", " yarn.ua ", " Yarn ", " good ", [], []);

        supplier.Address.Should().Be("Kyiv");
        supplier.Email.Should().Be("info@yarn.ua");
        supplier.WebSite.Should().Be("yarn.ua");
        supplier.Service.Should().Be("Yarn");
        supplier.Notes.Should().Be("good");
    }

    [Fact]
    public void Update_WithTheSameCardNumberTwice_ThrowsBusinessRule()
    {
        var supplier = NewSupplier();

        Action act = () => supplier.Update("Yarn", null, null, null, null, null, [], [CardA, CardA]);

        act.ShouldThrowBusinessRule();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void Update_WithBlankName_ThrowsValidation_AndKeepsName(string? name)
    {
        var supplier = NewSupplier();

        Action act = () => supplier.Update(name!, null, null, null, null, null, [], []);

        act.ShouldThrowValidation();
        supplier.Name.Should().Be("Yarn Co");
    }

    [Fact]
    public void Update_WithNullLists_ThrowsValidation()
    {
        var supplier = NewSupplier();

        Action contacts = () => supplier.Update("Yarn", null, null, null, null, null, null!, []);
        Action cards = () => supplier.Update("Yarn", null, null, null, null, null, [], null!);

        contacts.ShouldThrowValidation();
        cards.ShouldThrowValidation();
    }

    // ---- Contacts ----

    [Fact]
    public void AddContactPerson_AddsNewContact()
    {
        var supplier = NewSupplier(contacts: [Olena]);

        supplier.AddContactPerson(Ivan);

        supplier.ContactPersons.Should().Equal(Olena, Ivan);
    }

    [Fact]
    public void AddContactPerson_ExistingContact_IsIgnored()
    {
        var supplier = NewSupplier(contacts: [Olena]);

        supplier.AddContactPerson(new ContactPerson("Olena", "olena@mail.ua", "050"));

        supplier.ContactPersons.Should().ContainSingle();
    }

    [Fact]
    public void AddContactPerson_Null_ThrowsValidation()
    {
        var supplier = NewSupplier();

        Action act = () => supplier.AddContactPerson(null!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void RemoveContactPerson_RemovesEqualContact()
    {
        var supplier = NewSupplier(contacts: [Olena, Ivan]);

        supplier.RemoveContactPerson(new ContactPerson("Olena", "olena@mail.ua", "050"));

        supplier.ContactPersons.Should().Equal(Ivan);
    }

    [Fact]
    public void RemoveContactPerson_Missing_ThrowsBusinessRule()
    {
        var supplier = NewSupplier(contacts: [Olena]);

        Action act = () => supplier.RemoveContactPerson(Ivan);

        act.ShouldThrowBusinessRule();
    }

    // ---- Cards ----

    [Fact]
    public void AddPaymentCard_AddsNewCard()
    {
        var supplier = NewSupplier(cards: [CardA]);

        supplier.AddPaymentCard(CardB);

        supplier.PaymentCards.Should().Equal(CardA, CardB);
    }

    [Fact]
    public void AddPaymentCard_WithListedNumber_ThrowsBusinessRule()
    {
        var supplier = NewSupplier(cards: [CardA]);

        Action act = () => supplier.AddPaymentCard(new PaymentCard(new CardNumber("4111111111111111"), "Other owner"));

        act.ShouldThrowBusinessRule();
        supplier.PaymentCards.Should().ContainSingle();
    }

    [Fact]
    public void AddPaymentCard_Null_ThrowsValidation()
    {
        var supplier = NewSupplier();

        Action act = () => supplier.AddPaymentCard(null!);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void RemovePaymentCard_RemovesCardByNumber()
    {
        var supplier = NewSupplier(cards: [CardA, CardB]);

        supplier.RemovePaymentCard(new CardNumber("4111111111111111"));

        supplier.PaymentCards.Should().Equal(CardB);
    }

    [Fact]
    public void RemovePaymentCard_Missing_ThrowsBusinessRule()
    {
        var supplier = NewSupplier(cards: [CardA]);

        Action act = () => supplier.RemovePaymentCard(new CardNumber("5500000000000004"));

        act.ShouldThrowBusinessRule();
    }

    private static Supplier NewSupplier(ContactPerson[]? contacts = null, PaymentCard[]? cards = null) =>
        new(Guid.NewGuid(), "Yarn Co", null, null, null, null, null, SomeDate, contacts ?? [], cards ?? []);
}
