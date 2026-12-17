using System;
using FluentAssertions;
using Mushka.Domain.Finance.Expenses;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;
using static Mushka.Domain.Tests.TestData.TestValues;

namespace Mushka.Domain.Tests.Finance.Expenses;

public class ExpenseTests
{
    [Fact]
    public void Ctor_WithValidData_SetsPropertiesAndTrimsText()
    {
        var id = Guid.NewGuid();

        var expense = new Expense(
            id, SomeDate, ExpenseCategory.Design, "  Logo  ", Uah(500m), PaymentMethod.TransferToCard, " Studio ", " paid in full ");

        expense.Id.Should().Be(id);
        expense.ExpenseDate.Should().Be(SomeDate);
        expense.Category.Should().Be(ExpenseCategory.Design);
        expense.Purpose.Should().Be("Logo");
        expense.Amount.Value.Should().Be(500m);
        expense.PaymentMethod.Should().Be(PaymentMethod.TransferToCard);
        expense.SupplierName.Should().Be("Studio");
        expense.Notes.Should().Be("paid in full");
    }

    [Fact]
    public void Ctor_WithoutOptionalText_LeavesThemNull()
    {
        var expense = NewExpense();

        expense.SupplierName.Should().BeNull();
        expense.Notes.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_WithBlankPurpose_ThrowsValidation(string? purpose)
    {
        Action act = () => new Expense(Guid.NewGuid(), SomeDate, ExpenseCategory.Other, purpose!, Uah(1m), PaymentMethod.Cash);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithNullAmount_ThrowsValidation()
    {
        Action act = () => new Expense(Guid.NewGuid(), SomeDate, ExpenseCategory.Other, "Ads", null!, PaymentMethod.Cash);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithZeroAmount_ThrowsBusinessRule()
    {
        Action act = () => new Expense(Guid.NewGuid(), SomeDate, ExpenseCategory.Other, "Ads", Money.Zero(), PaymentMethod.Cash);

        act.ShouldThrowBusinessRule();
    }

    [Fact]
    public void Update_WithValidData_ReplacesAllValues()
    {
        var expense = NewExpense();
        var newDate = SomeDate.AddDays(3);

        expense.Update(newDate, ExpenseCategory.Promo, " Flyers ", Uah(0.01m), PaymentMethod.LiqPay, " Print shop ", " rush ");

        expense.ExpenseDate.Should().Be(newDate);
        expense.Category.Should().Be(ExpenseCategory.Promo);
        expense.Purpose.Should().Be("Flyers");
        expense.Amount.Value.Should().Be(0.01m);
        expense.PaymentMethod.Should().Be(PaymentMethod.LiqPay);
        expense.SupplierName.Should().Be("Print shop");
        expense.Notes.Should().Be("rush");
    }

    [Fact]
    public void Update_WithoutOptionalText_ClearsThem()
    {
        var expense = new Expense(Guid.NewGuid(), SomeDate, ExpenseCategory.Other, "Ads", Uah(1m), PaymentMethod.Cash, "Who", "Note");

        expense.Update(SomeDate, ExpenseCategory.Other, "Ads", Uah(1m), PaymentMethod.Cash);

        expense.SupplierName.Should().BeNull();
        expense.Notes.Should().BeNull();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void Update_WithBlankPurpose_ThrowsValidation_AndKeepsValues(string? purpose)
    {
        var expense = NewExpense();

        Action act = () => expense.Update(SomeDate, ExpenseCategory.Other, purpose!, Uah(1m), PaymentMethod.Cash);

        act.ShouldThrowValidation();
        expense.Purpose.Should().Be("Ads");
    }

    [Fact]
    public void Update_WithNullAmount_ThrowsValidation()
    {
        var expense = NewExpense();

        Action act = () => expense.Update(SomeDate, ExpenseCategory.Other, "Ads", null!, PaymentMethod.Cash);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Update_WithZeroAmount_ThrowsBusinessRule_AndKeepsValues()
    {
        var expense = NewExpense();

        Action act = () => expense.Update(SomeDate, ExpenseCategory.Other, "Other", Money.Zero(), PaymentMethod.Cash);

        act.ShouldThrowBusinessRule();
        expense.Amount.Value.Should().Be(25m);
        expense.Purpose.Should().Be("Ads");
    }

    private static Expense NewExpense() =>
        new(Guid.NewGuid(), SomeDate, ExpenseCategory.Advertising, "Ads", Uah(25m), PaymentMethod.Cash);
}
