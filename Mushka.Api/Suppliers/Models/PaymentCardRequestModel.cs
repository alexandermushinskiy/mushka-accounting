using System;

namespace Mushka.Api.Suppliers.Models;

public class PaymentCardRequestModel
{
    public string Number { get; set; }

    public string Owner { get; set; }
}
