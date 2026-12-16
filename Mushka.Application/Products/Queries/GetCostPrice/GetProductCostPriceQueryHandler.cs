using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Application.Providers;
using Mushka.Domain.Catalog.Products;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Products.Queries.GetCostPrice;

public sealed class GetProductCostPriceQueryHandler : IQueryHandler<GetProductCostPriceQuery, GetProductCostPriceReadModel>
{
    private readonly IProductRepository _productRepository;
    private readonly ICostPriceProvider _costPriceProvider;

    public GetProductCostPriceQueryHandler(IProductRepository productRepository, ICostPriceProvider costPriceProvider)
    {
        _productRepository = productRepository;
        _costPriceProvider = costPriceProvider;
    }

    public async ValueTask<GetProductCostPriceReadModel> Handle(GetProductCostPriceQuery query, CancellationToken cancellationToken)
    {
        var sku = new Sku(query.Sku);
        if (!await _productRepository.SkuExistsAsync(sku, cancellationToken: cancellationToken))
        {
            throw new EntityNotFoundException(ProductErrors.ProductNotFound);
        }

        var costPrice = await _costPriceProvider.CalculateAsync(sku, query.ProductsCount, cancellationToken);

        return new GetProductCostPriceReadModel(costPrice);
    }
}
