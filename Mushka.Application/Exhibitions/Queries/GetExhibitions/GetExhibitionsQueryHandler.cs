using Mediator;
using Mushka.Domain.Sales.Exhibitions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Mushka.Application.Exhibitions.Queries.GetExhibitions;

public sealed class GetExhibitionsQueryHandler : IQueryHandler<GetExhibitionsQuery, IReadOnlyCollection<ExhibitionListItemReadModel>>
{
    private readonly IExhibitionRepository _exhibitionRepository;

    public GetExhibitionsQueryHandler(IExhibitionRepository exhibitionRepository)
    {
        _exhibitionRepository = exhibitionRepository;
    }

    public async ValueTask<IReadOnlyCollection<ExhibitionListItemReadModel>> Handle(
        GetExhibitionsQuery query,
        CancellationToken cancellationToken)
    {
        var exhibitions = await _exhibitionRepository.GetListAsync(cancellationToken: cancellationToken);
        var readModels = exhibitions.Select(ToReadModel).ToList();
        return readModels;
    }

    private ExhibitionListItemReadModel ToReadModel(Exhibition exhibition)
    {
        var readmodel = new ExhibitionListItemReadModel(
            exhibition.Id,
            exhibition.Name,
            exhibition.FromDate,
            exhibition.ToDate,
            exhibition.City,
            exhibition.ParticipationCost?.Sum.Value ?? 0,
            exhibition.Lines.Sum(line => line.Quantity.Value));

        return readmodel;
    }
}