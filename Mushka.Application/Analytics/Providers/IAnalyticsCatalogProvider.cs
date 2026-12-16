using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Analytics.Providers;

/// <summary>
/// Analytics tracks only the products we actually make: socks, knee-highs and stockings
/// (packaging and auxiliary items are excluded). Replaces the legacy "socks category" filter.
/// </summary>
public interface IAnalyticsCatalogProvider
{
    /// <summary>The product types included in analytics.</summary>
    IReadOnlyCollection<ProductType> TrackedTypes { get; }

    /// <summary>Variants of tracked products, keyed by SKU value.</summary>
    Task<IReadOnlyDictionary<string, TrackedVariant>> GetTrackedVariantsAsync(CancellationToken cancellationToken);
}

public sealed record TrackedVariant(string Name, string? SizeName, string VendorCode);
