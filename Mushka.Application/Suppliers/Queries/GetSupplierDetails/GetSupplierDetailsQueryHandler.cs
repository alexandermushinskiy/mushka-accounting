using System;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Suppliers.Converters;
using Mushka.Application.Exceptions;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Suppliers.Queries.Describe;

public sealed class GetSupplierDetailsQueryHandler : IQueryHandler<GetSupplierDetailsQuery, SupplierDetailsReadModel>
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ISupplyRepository _supplyRepository;
    private readonly ISupplierDetailsConverter _converter;

    public GetSupplierDetailsQueryHandler(
        ISupplierRepository supplierRepository,
        ISupplyRepository supplyRepository,
        ISupplierDetailsConverter converter)
    {
        _supplierRepository = supplierRepository;
        _supplyRepository = supplyRepository;
        _converter = converter;
    }

    public async ValueTask<SupplierDetailsReadModel> Handle(GetSupplierDetailsQuery query, CancellationToken cancellationToken)
    {
        var supplier = await GetSupplier(query.SupplierId, cancellationToken);

        var suppliesCount = await _supplyRepository.GetCountAsync(
            supply => supply.SupplierId == supplier.Id,
            cancellationToken);

        return _converter.ToReadModel(supplier, suppliesCount);
    }

    private async Task<Supplier> GetSupplier(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(supplier, SupplierErrors.SupplierNotFound);
        return supplier!;
    }
}
