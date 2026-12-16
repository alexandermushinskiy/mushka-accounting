using System;
using Mediator;

namespace Mushka.Application.Products.Queries.GetProductDetails;

public sealed record GetProductDetailsQuery(Guid ProductId) : IQuery<ProductDetailsReadModel>;
