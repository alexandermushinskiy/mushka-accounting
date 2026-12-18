using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exceptions;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Products.Queries.GetProductDetails;

public sealed class GetProductDetailsQueryHandler : IQueryHandler<GetProductDetailsQuery, ProductDetailsReadModel>
{
    private readonly IProductRepository _productRepository;

    public GetProductDetailsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async ValueTask<ProductDetailsReadModel> Handle(GetProductDetailsQuery query, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(query.ProductId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(product, ProductErrors.ProductNotFound);

        var readModel = ToReadModel(product!);
        return readModel;
    }

    private static ProductDetailsReadModel ToReadModel(Product product)
    {
        var hosiery = product as HosieryProduct;

        return new ProductDetailsReadModel(
            product.Id,
            product.Name,
            product.Description,
            product.Type.ToString(),
            product is HosieryProduct,
            product.IsArchived,
            hosiery?.KnitType,
            hosiery?.Height,
            product.Variants.Select(ToVariant).ToList());
    }

    private static ProductVariantReadModel ToVariant(ProductVariant variant) =>
        new ProductVariantReadModel(
            variant.Sku.Value,
            variant.SizeName,
            variant.Price.Value,
            variant.Status == VariantStatus.Active,
            variant.Status == VariantStatus.Archived);
}
