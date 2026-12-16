using Mushka.Domain.SharedKernel.Exceptions;
using Mushka.Domain.SharedKernel.Primitives;

namespace Mushka.Domain.SharedKernel.ValueObjects;

/// <summary>
/// An amount together with how it was paid. Replaces the legacy pairs
/// (Prepayment + PrepaymentMethod) and (DeliveryCost + DeliveryCostMethod), so the amount and
/// its method can never be set separately: either both exist or the payment doesn't.
/// </summary>
public sealed class Payment : ValueObject
{
    public Money Sum { get; private set; }
    public PaymentMethod Method { get; private set; }

    public Payment(Money sum, PaymentMethod method)
    {
        DomainValidationException.ThrowIfNull(sum);
        DomainValidationException.ThrowIf(sum.Value <= 0, "A payment sum must be greater than zero.");

        Sum = sum;
        Method = method;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Sum;
        yield return Method;
    }

    public override string ToString() => $"{Sum} ({Method})";
}
