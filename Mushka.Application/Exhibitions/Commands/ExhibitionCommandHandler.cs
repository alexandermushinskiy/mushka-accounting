using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mediator;
using Mushka.Application.Abstractions;
using Mushka.Application.Exceptions;
using Mushka.Domain.Sales.Exhibitions;
using Mushka.Domain.SharedKernel.Providers;
using Mushka.Domain.SharedKernel.ValueObjects;

namespace Mushka.Application.Exhibitions.Commands;

/// <summary>
/// Handles commands related to exhibitions, including create, update, and delete operations.
/// </summary>
public sealed class ExhibitionCommandHandler :
    ICommandHandler<CreateExhibitionCommand>,
    ICommandHandler<UpdateExhibitionCommand>,
    ICommandHandler<DeleteExhibitionCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExhibitionRepository _exhibitionRepository;
    private readonly IGuidProvider _guidProvider;

    public ExhibitionCommandHandler(
        IUnitOfWork unitOfWork,
        IExhibitionRepository exhibitionRepository,
        IGuidProvider guidProvider)
    {
        _unitOfWork = unitOfWork;
        _exhibitionRepository = exhibitionRepository;
        _guidProvider = guidProvider;
    }

    public async ValueTask<Unit> Handle(CreateExhibitionCommand command, CancellationToken cancellationToken)
    {
        var data = command.Exhibition;
        var lines = ConvertToLines(data.Lines);

        var exhibition = new Exhibition(
            _guidProvider.NewGuid(),
            data.Name,
            data.FromDate,
            data.ToDate,
            data.City,
            lines,
            ConvertToPayment(data.ParticipationCost),
            ConvertToPayment(data.AccommodationCost),
            ConvertToPayment(data.FareCost),
            data.Notes);

        await _exhibitionRepository.InsertAsync(exhibition, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(UpdateExhibitionCommand command, CancellationToken cancellationToken)
    {
        var exhibition = await GetExhibition(command.Id, cancellationToken);

        var data = command.Exhibition;
        var lines = ConvertToLines(data.Lines);

        exhibition.Update(
            data.Name,
            data.FromDate,
            data.ToDate,
            data.City,
            lines,
            ConvertToPayment(data.ParticipationCost),
            ConvertToPayment(data.AccommodationCost),
            ConvertToPayment(data.FareCost),
            data.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    public async ValueTask<Unit> Handle(DeleteExhibitionCommand command, CancellationToken cancellationToken)
    {
        var exhibition = await GetExhibition(command.ExhibitionId, cancellationToken);
        exhibition.Delete();

        _exhibitionRepository.Delete(exhibition);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Exhibition> GetExhibition(Guid exhibitionId, CancellationToken cancellationToken)
    {
        var exhibition = await _exhibitionRepository.GetByIdAsync(exhibitionId, cancellationToken);
        EntityNotFoundException.ThrowIfNull(exhibition, ExhibitionErrors.ExhibitionNotFound);
        return exhibition!;
    }

    private static List<ExhibitionLine> ConvertToLines(IEnumerable<ExhibitionLineData> lines) =>
        (lines ?? Enumerable.Empty<ExhibitionLineData>())
            .Select(line => new ExhibitionLine(new Sku(line.Sku),
                new Quantity(line.Quantity),
                new Money(line.UnitPrice),
                new Money(line.CostPrice)))
            .ToList();

    private static Payment? ConvertToPayment(PaymentData? payment) =>
        payment == null
            ? null
            : new Payment(new Money(payment.Amount), payment.Method);
}