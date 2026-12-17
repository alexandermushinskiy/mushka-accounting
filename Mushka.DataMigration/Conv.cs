using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Sales.CorporateOrders;
using Mushka.Domain.Sales.Orders;
using Mushka.Domain.SharedKernel.ValueObjects;
using Old = Mushka.Legacy.Domain.Entities;

namespace Mushka.DataMigration;

/// <summary>
/// Converts legacy primitives into the new value objects.
///
/// Policy ("copy data as is"): the value object's own constructor is used when the value is valid
/// (so the usual normalization applies: trimmed/upper-cased SKU, canonical phone, and so on; the new
/// EF converters re-apply it on every read anyway). If the constructor rejects the value, the value is
/// stored exactly as it is in the legacy row and a warning is recorded.
/// </summary>
internal sealed class Conv(Report report)
{
    private const string NotAvailable = "N/A";

    public Money ToMoney(decimal value, string where)
    {
        try
        {
            return new Money(value);
        }
        catch (Exception)
        {
            report.Warn("Money stored as is (negative)", $"{where}: {value}");
            return Raw.Make<Money>(("Value", value));
        }
    }

    public Quantity ToQuantity(int value, string where)
    {
        try
        {
            return new Quantity(value);
        }
        catch (Exception)
        {
            report.Warn("Quantity stored as is (negative)", $"{where}: {value}");
            return Raw.Make<Quantity>(("Value", value));
        }
    }

    public Sku ToSku(string value, string where)
    {
        try
        {
            return new Sku(value);
        }
        catch (Exception)
        {
            report.Warn("SKU stored as is (blank)", where);
            return Raw.Make<Sku>(("Value", value ?? string.Empty));
        }
    }

    public Size? ToSize(string? label, string where)
    {
        if (string.IsNullOrWhiteSpace(label))
        {
            report.Warn("Size is blank, variant has no size", where);
            return null;
        }

        return new Size(label);
    }

    public OrderNumber ToOrderNumber(string? value, string where)
    {
        try
        {
            return new OrderNumber(value!);
        }
        catch (Exception)
        {
            report.Warn("Order number stored as is (blank)", where);
            return Raw.Make<OrderNumber>(("Value", value ?? string.Empty));
        }
    }

    public Discount ToDiscount(int? percent, string where)
    {
        var value = percent ?? 0;

        try
        {
            return new Discount(value);
        }
        catch (Exception)
        {
            report.Warn("Discount stored as is (outside 0..100)", $"{where}: {value}");
            return Raw.Make<Discount>(("Percent", value));
        }
    }

    public TaxRate ToTax(int? percent, string where)
    {
        var value = percent ?? 0;

        try
        {
            return new TaxRate(value);
        }
        catch (Exception)
        {
            report.Warn("Tax stored as is (outside 0..100)", $"{where}: {value}");
            return Raw.Make<TaxRate>(("Percent", value));
        }
    }

    // A blank first or last name becomes "N/A".
    public PersonName ToPersonName(string? firstName, string? lastName, string where)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            report.Warn("Person name part is blank, stored as N/A", $"{where}: '{firstName}' '{lastName}'");
        }

        return new PersonName(
            string.IsNullOrWhiteSpace(firstName) ? NotAvailable : firstName,
            string.IsNullOrWhiteSpace(lastName) ? NotAvailable : lastName);
    }

    // A blank phone, or one that is not a valid number (not 7-15 digits), is replaced with a fake one:
    // the new EF converter calls new PhoneNumber(value) on every read, and that throws for anything invalid.
    private const string FakePhone = "+11111111111";

    public PhoneNumber ToPhone(string? value, string where)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            try
            {
                return new PhoneNumber(value);
            }
            catch (Exception)
            {
                // falls through to the fake number below
            }
        }

        report.Warn($"Phone is blank or invalid, stored as fake {FakePhone}", $"{where}: '{value}'");
        return new PhoneNumber(FakePhone);
    }

    /// <summary>
    /// The delivery address is optional. A legacy row with both city and region blank has no address;
    /// with only one of them blank the address is kept as is, the blank part is stored empty.
    /// </summary>
    public DeliveryAddress? ToDeliveryAddress(string? city, string? region, string where)
    {
        var noCity = string.IsNullOrWhiteSpace(city);
        var noRegion = string.IsNullOrWhiteSpace(region);

        if (noCity && noRegion)
        {
            return null;
        }

        if (noCity || noRegion)
        {
            report.Warn("Delivery address stored as is (city or region is blank)", $"{where}: '{city}' '{region}'");
            return Raw.Make<DeliveryAddress>(("City", city?.Trim() ?? string.Empty), ("Region", region?.Trim() ?? string.Empty));
        }

        return new DeliveryAddress(city!, region!);
    }

    /// <summary>A blank legacy email means "no email" (the new column is nullable).</summary>
    public EmailAddress? ToEmail(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : new EmailAddress(value);
    }

    public CardNumber ToCardNumber(string? value, string where)
    {
        try
        {
            return new CardNumber(value!);
        }
        catch (Exception)
        {
            report.Warn("Card number stored as is (not 13-19 digits)", where);
            return Raw.Make<CardNumber>(("Value", value ?? string.Empty));
        }
    }

    public CorporateClient ToClient(string? company, string? contact, string? email, string? phone, string where)
    {
        try
        {
            return new CorporateClient(company!, contact, email, phone);
        }
        catch (Exception)
        {
            report.Warn("Corporate client stored as is (blank company)", where);
            return Raw.Make<CorporateClient>(
                ("CompanyName", company ?? string.Empty),
                ("ContactPerson", contact),
                ("Email", email),
                ("Phone", phone));
        }
    }

    /// <summary>
    /// Amount + method pair to <see cref="Payment"/>. No amount (or zero) means there was no such payment.
    /// An amount without a method gets <paramref name="fallbackMethod"/>.
    /// </summary>
    public Payment? ToPayment(
        decimal? amount,
        Old.PaymentMethod? method,
        Old.PaymentMethod? fallbackMethod,
        string where)
    {
        if (amount is null or 0m)
        {
            return null;
        }

        var legacyMethod = method;
        if (legacyMethod is null)
        {
            legacyMethod = fallbackMethod ?? Old.PaymentMethod.Cash;
            report.Warn("Payment had no method, used the main payment method", where);
        }

        var newMethod = ToMethod(legacyMethod.Value);
        var money = ToMoney(amount.Value, where);

        try
        {
            return new Payment(money, newMethod);
        }
        catch (Exception)
        {
            report.Warn("Payment stored as is (invalid amount or method)", $"{where}: {amount} {legacyMethod}");
            return Raw.Make<Payment>(("Sum", money), ("Method", newMethod));
        }
    }

    public PaymentMethod ToMethod(Old.PaymentMethod method) => (PaymentMethod)(int)method;

    // Legacy DateTime values are read as UTC.
    public DateTime ToUtc(DateTime value) =>
        DateTime.SpecifyKind(value, DateTimeKind.Utc);

    public static DateOnly ToDate(DateTime value) => DateOnly.FromDateTime(value);
}
