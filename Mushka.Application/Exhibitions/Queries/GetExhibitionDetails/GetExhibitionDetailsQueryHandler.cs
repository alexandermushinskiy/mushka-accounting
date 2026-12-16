using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Exhibitions.Converters;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.Catalog.Products;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitionDetails;

public sealed class GetExhibitionDetailsQueryHandler : IQueryHandler<GetExhibitionDetailsQuery, ExhibitionDetailsReadModel>
{
    private readonly IExhibitionRepository _exhibitionRepository;
    private readonly IProductRepository _productRepository;
    private readonly IExhibitionDetailsConverter _converter;

    public GetExhibitionDetailsQueryHandler(
        IExhibitionRepository exhibitionRepository,
        IProductRepository productRepository,
        IExhibitionDetailsConverter converter)
    {
        _exhibitionRepository = exhibitionRepository;
        _productRepository = productRepository;
        _converter = converter;
    }

    public async ValueTask<ExhibitionDetailsReadModel> Handle(GetExhibitionDetailsQuery query, CancellationToken cancellationToken)
    {
        var exhibition = await GetExhibition(query.ExhibitionId, cancellationToken);

        // Lines only know the SKU: names and sizes come from the catalog.
        var skus = exhibition.Lines.Select(line => line.Sku).ToList();
        var products = await _productRepository.GetListAsync(
            product => product.Variants.Any(variant => skus.Contains(variant.Sku)),
            cancellationToken);

        return _converter.ToReadModel(exhibition, products);
    }

    private async Task<Exhibition> GetExhibition(Guid exhibitionId, CancellationToken cancellationToken)
    {
        var exhibition = await _exhibitionRepository.GetByIdAsync(exhibitionId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(exhibition, ExhibitionErrors.ExhibitionNotFound);

        return exhibition!;
    }
}