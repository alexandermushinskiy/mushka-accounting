using System;

namespace Mushka.Application.Analytics.Queries.GetSoldProductsCount;

public sealed record SoldProductReadModel(DateTime CreatedOn, int Quantity);