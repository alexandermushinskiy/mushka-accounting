using System;
using System.Collections.Generic;
using System.Linq;
using Mushka.Api.ClientModels.Exhibition;
using Mushka.Application.Exhibitions.Commands;

namespace Mushka.Api.Converters.Exhibitions;

public sealed class ExhibitionRequestConverter : IExhibitionRequestConverter
{
    public CreateExhibitionCommand ToCreateCommand(ExhibitionRequestModel request) =>
        new CreateExhibitionCommand(ToDetails(request));

    public UpdateExhibitionCommand ToUpdateCommand(Guid id, ExhibitionRequestModel request) =>
        new UpdateExhibitionCommand(id, ToDetails(request));

    private static ExhibitionDetails ToDetails(ExhibitionRequestModel request) =>
        new ExhibitionDetails(
            request.Name,
            request.FromDate,
            request.ToDate,
            request.City,
            ToPayment(request.ParticipationCost),
            ToPayment(request.AccommodationCost),
            ToPayment(request.FareCost),
            request.Profit,
            request.Notes,
            ToLines(request.Lines));

    private static PaymentData ToPayment(PaymentRequestModel payment) =>
        payment == null ? null : new PaymentData(payment.Amount, payment.Method);

    private static IReadOnlyList<ExhibitionLineData> ToLines(IEnumerable<ExhibitionLineRequestModel> lines) =>
        (lines ?? Enumerable.Empty<ExhibitionLineRequestModel>())
            .Select(line => new ExhibitionLineData(
                line.Sku,
                line.Quantity,
                line.UnitPrice,
                line.CostPrice))
            .ToList();
}
