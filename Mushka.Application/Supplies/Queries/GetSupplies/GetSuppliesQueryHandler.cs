using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Supplies.Converters;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Supplies.Queries.GetSupplies;

public sealed class GetSuppliesQueryHandler : IQueryHandler<GetSuppliesQuery, IReadOnlyList<SupplyListItemReadModel>>
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISupplierListItemConverter _converter;

    public GetSuppliesQueryHandler(
        ISupplyRepository supplyRepository,
        ISupplierRepository supplierRepository,
        IProductRepository productRepository,
        ISupplierListItemConverter converter)
    {
        _supplyRepository = supplyRepository;
        _supplierRepository = supplierRepository;
        _productRepository = productRepository;
        _converter = converter;
    }

    public async ValueTask<IReadOnlyList<SupplyListItemReadModel>> Handle(GetSuppliesQuery query, CancellationToken cancellationToken)
    {
        // TODO: optimize query to avoid loading all supplies and suppliers into memory.
        var allSupplies = await _supplyRepository.GetListAsync(cancellationToken: cancellationToken);
        var suppliers = await _supplierRepository.GetListAsync(cancellationToken: cancellationToken);
        var supplierNames = suppliers.ToDictionary(supplier => supplier.Id, supplier => supplier.Name);

        IEnumerable<Supply> supplies = allSupplies;

        if (!string.IsNullOrEmpty(query.SearchKey))
        {
            // A supply matches by its description or by the name of its supplier.
            supplies = supplies.Where(supply =>
                Contains(supplierNames.GetValueOrDefault(supply.SupplierId), query.SearchKey) ||
                Contains(supply.Description, query.SearchKey));
        }

        if (query.ProductId is not null)
        {
            // Supply lines only know the SKU: the product is looked up through its variants.
            var product = await _productRepository.GetByIdAsync(query.ProductId.Value, cancellationToken);
            var skus = product?.Variants.Select(variant => variant.Sku).ToHashSet() ?? new HashSet<Sku>();

            supplies = supplies.Where(supply => supply.Lines.Any(line => skus.Contains(line.Sku)));
        }

        // Same order as before: by supplier name, then by request date.
        var ordered = supplies
            .OrderBy(supply => supplierNames.GetValueOrDefault(supply.SupplierId), StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(supply => supply.RequestDate)
            .ToList();

        return _converter.ToReadModel(ordered, suppliers, allSupplies.Count());
    }

    private static bool Contains(string? value, string key) =>
        value != null && value.Contains(key, StringComparison.CurrentCultureIgnoreCase);
}
