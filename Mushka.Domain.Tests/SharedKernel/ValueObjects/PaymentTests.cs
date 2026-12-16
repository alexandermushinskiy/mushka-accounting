using System;
using FluentAssertions;
using Mushka.Domain.SharedKernel.ValueObjects;
using Mushka.Domain.Tests.TestData;
using Xunit;

namespace Mushka.Domain.Tests.SharedKernel.ValueObjects;

public class PaymentTests
{
    [Fact]
    public void Ctor_WithPositiveSum_StoresSumAndMethod()
    {
        var payment = new Payment(new Money(150m), PaymentMethod.LiqPay);

        payment.Sum.Value.Should().Be(150m);
        payment.Method.Should().Be(PaymentMethod.LiqPay);
    }

    [Fact]
    public void Ctor_WithSmallestPositiveSum_Succeeds()
    {
        var payment = new Payment(new Money(0.01m), PaymentMethod.Cash);

        payment.Sum.Value.Should().Be(0.01m);
    }

    [Fact]
    public void Ctor_WithZeroSum_ThrowsValidation()
    {
        Action act = () => new Payment(Money.Zero(), PaymentMethod.Cash);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Ctor_WithNullSum_ThrowsValidation()
    {
        Action act = () => new Payment(null!, PaymentMethod.Cash);

        act.ShouldThrowValidation();
    }

    [Fact]
    public void Equality_IsBySumAndMethod()
    {
        var payment = new Payment(new Money(10m), PaymentMethod.Cash);

        payment.Should().Be(new Payment(new Money(10m), PaymentMethod.Cash));
        payment.Should().NotBe(new Payment(new Money(10m), PaymentMethod.TransferToCard));
        payment.Should().NotBe(new Payment(new Money(11m), PaymentMethod.Cash));
    }
}
