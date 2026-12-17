using System;

namespace Mushka.Api.ClientModels.Supplier;

public class PaymentCardRequestModel
{
    public string Number { get; set; }

    public string Owner { get; set; }
}
