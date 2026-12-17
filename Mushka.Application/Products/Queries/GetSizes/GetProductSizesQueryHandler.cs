using Mediator;
using Mushka.Domain.Catalog.Products;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Products.Queries.GetSizes;

public sealed class GetProductSizesQueryHandler : IQueryHandler<GetProductSizesQuery, IEnumerable<ProductSizeReadModel>>
{
    private readonly IProductRepository _productRepository;

    public GetProductSizesQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async ValueTask<IEnumerable<ProductSizeReadModel>> Handle(GetProductSizesQuery query, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetListAsync(cancellationToken: cancellationToken);

        var sizes = products
            .SelectMany(product => product.Variants)
            .Select(variant => variant.Hosiery?.Size)
            .OfType<Size>()
            .Distinct()
            .OrderBy(size => size.Label)
            .ToList();

        return sizes.Select(s => new ProductSizeReadModel(s.Label)).ToList();
    }
}
