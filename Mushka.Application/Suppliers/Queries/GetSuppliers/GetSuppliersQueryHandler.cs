using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Domain.Procurement.Suppliers;
using Mushka.Domain.Procurement.Supplies;

namespace Mushka.Application.Suppliers.Queries.GetSuppliers;

public sealed class GetSuppliersQueryHandler : IQueryHandler<GetSuppliersQuery, IReadOnlyList<SupplierListItemReadModel>>
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly ISupplyRepository _supplyRepository;

    public GetSuppliersQueryHandler(
        ISupplierRepository supplierRepository,
        ISupplyRepository supplyRepository)
    {
        _supplierRepository = supplierRepository;
        _supplyRepository = supplyRepository;
    }

    public async ValueTask<IReadOnlyList<SupplierListItemReadModel>> Handle(GetSuppliersQuery query, CancellationToken cancellationToken)
    {
        var suppliers = (await _supplierRepository.GetListAsync(cancellationToken: cancellationToken))
            .OrderBy(supplier => supplier.Name)
            .ToList();

        var suppliesCounts = await GetSuppliesCounts(suppliers, cancellationToken);

        var readModels = suppliers
            .Select(supplier => ToReadModel(supplier, suppliesCounts.GetValueOrDefault(supplier.Id)))
            .ToList();

        return readModels;
    }

    private async Task<Dictionary<Guid, int>> GetSuppliesCounts(IEnumerable<Supplier> suppliers, CancellationToken cancellationToken)
    {
        // TODO: Can be improve by using signgle query to db?
        var suppliesCounts = new Dictionary<Guid, int>();
        foreach (var supplier in suppliers)
        {
            var supplierId = supplier.Id;
            suppliesCounts[supplierId] = await _supplyRepository.GetCountAsync(
                supply => supply.SupplierId == supplierId,
                cancellationToken);
        }

        return suppliesCounts;
    }

    private static SupplierListItemReadModel ToReadModel(Supplier supplier, int suppliesCount) =>
        new SupplierListItemReadModel(
            supplier.Id,
            supplier.Name,
            supplier.Address,
            supplier.Email,
            supplier.WebSite,
            supplier.Service,
            suppliesCount,
            supplier.ContactPersons.Select(cp => new ContactPersonReadModel(cp.Name, cp.Email, cp.Phones)).ToList());
}
