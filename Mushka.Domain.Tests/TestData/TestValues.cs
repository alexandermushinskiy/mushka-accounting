using System;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Domain.Tests.TestData;

/// <summary>Short factories for the shared value objects, meant for <c>using static</c>.</summary>
internal static class TestValues
{
    public static readonly DateTime SomeDate = new(2026, 12, 1, 10, 0, 0);

    public static Money Uah(decimal value) => new(value);

    public static Quantity Units(int value) => new(value);

    public static Sku SkuOf(string value) => new(value);

    public static Payment Paid(decimal sum, PaymentMethod method = PaymentMethod.Cash) => new(new Money(sum), method);
}
