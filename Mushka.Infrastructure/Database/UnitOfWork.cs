using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Mushka.Application.Exceptions;
using Mushka.Application.Abstractions;
using Mushka.Domain.SharedKernel.Primitives;
using Mushka.Infrastructure.Events;

namespace Mushka.Infrastructure.Database;

internal class UnitOfWork : IUnitOfWork
{
    private readonly MushkaDbContext _dbContext;
    private readonly IDomainEventDispatcher _eventPublisher;

    public UnitOfWork(
         MushkaDbContext dbContext,
         IDomainEventDispatcher eventPublisher)
    {
        _dbContext = dbContext;
        _eventPublisher = eventPublisher;
    }

    public void DiscardPendingChanges()
    {
        ClearChangeTracker();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await PublishDomainEvents(cancellationToken);
        return await InternalSaveChanges(cancellationToken);
    }

    private async Task PublishDomainEvents(CancellationToken cancellationToken)
    {
        // Handlers may change other aggregates (e.g. StockItem.Sell), which raise events of their own,
        // so keep collecting until nothing new appears.
        while (true)
        {
            var aggregateRoots = _dbContext.ChangeTracker
                .Entries<AggregateRoot>()
                .Where(e => e.Entity.DomainEvents.Count > 0)
                .Select(e => e.Entity)
                .ToList();

            if (aggregateRoots.Count == 0)
            {
                return;
            }

            var domainEvents = new List<DomainEvent>();
            foreach (var aggregateRoot in aggregateRoots)
            {
                domainEvents.AddRange(aggregateRoot.DomainEvents);
                aggregateRoot.ClearDomainEvents();
            }

            await _eventPublisher.DispatchAsync(domainEvents, cancellationToken);
        }
    }

    private async Task<int> InternalSaveChanges(CancellationToken cancellationToken)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            ClearChangeTracker();
            throw new ConflictException(
                "The record was changed or deleted by someone else. Reload it and try again.", exception);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            ClearChangeTracker();
            throw new ConflictException("A record with the same unique value already exists.", exception);
        }
        catch (DbUpdateException)
        {
            ClearChangeTracker();
            throw;
        }
    }

    // SQL Server: 2601 = duplicate key in a unique index, 2627 = unique/primary key constraint violation.
    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 2601 or 2627 };
    }

    private void ClearChangeTracker() => _dbContext.ChangeTracker.Clear();
}
