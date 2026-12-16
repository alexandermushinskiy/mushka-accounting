using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Supplies.Converters;
using Mushka.Application.Exceptions;
using Mushka.Domain.Procurement.Supplies;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.Procurement.Suppliers;

namespace Mushka.Application.Supplies.Queries.GetSupplyDetails;

public sealed class GetSupplyDetailsQueryHandler : IQueryHandler<GetSupplyDetailsQuery, SupplyDetailsReadModel>
{
    private readonly ISupplyRepository _supplyRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISupplyDetailsConverter _converter;

    public GetSupplyDetailsQueryHandler(
        ISupplyRepository supplyRepository,
        ISupplierRepository supplierRepository,
        IProductRepository productRepository,
        ISupplyDetailsConverter converter)
    {
        _supplyRepository = supplyRepository;
        _supplierRepository = supplierRepository;
        _productRepository = productRepository;
        _converter = converter;
    }

    public async ValueTask<SupplyDetailsReadModel> Handle(GetSupplyDetailsQuery query, CancellationToken cancellationToken)
    {
        // TODO: Consider using a single query to get supply, supplier and products to reduce the number of database calls.
        var supply = await GetSupply(query.SupplyId, cancellationToken);
        var supplier = await _supplierRepository.GetByIdAsync(supply.SupplierId, cancellationToken);

        // Lines only know the SKU: names and sizes come from the catalog.
        var skus = supply.Lines.Select(line => line.Sku).ToList();
        var products = await _productRepository.GetListAsync(
            product => product.Variants.Any(variant => skus.Contains(variant.Sku)),
            cancellationToken);

        return _converter.ToReadModel(supply, supplier, products);
    }

    private async Task<Supply> GetSupply(Guid supplyId, CancellationToken cancellationToken)
    {
        var supply = await _supplyRepository.GetByIdAsync(supplyId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(supply, SupplyErrors.SupplyNotFound);

        return supply!;
    }
}
