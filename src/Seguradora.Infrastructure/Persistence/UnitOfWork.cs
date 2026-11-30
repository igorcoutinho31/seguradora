using MediatR;
using Seguradora.Application.Common;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Domain.Common;

namespace Seguradora.Infrastructure.Persistence;

/// <summary>Saves changes and then dispatches every domain event collected by
/// tracked aggregates through MediatR (Observer pattern), wrapped in
/// DomainEventNotification&lt;T&gt; so Application-layer handlers can subscribe.</summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly SeguradoraDbContext _context;
    private readonly IPublisher _publisher;

    public UnitOfWork(SeguradoraDbContext context, IPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var aggregates = _context.ChangeTracker.Entries<AggregateRoot>()
            .Select(e => e.Entity)
            .Where(a => a.DomainEvents.Count != 0)
            .ToList();

        var result = await _context.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
        {
            var events = aggregate.DomainEvents.ToList();
            aggregate.ClearDomainEvents();

            foreach (var domainEvent in events)
            {
                var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
                var notification = (INotification)Activator.CreateInstance(notificationType, domainEvent)!;
                await _publisher.Publish(notification, cancellationToken);
            }
        }

        return result;
    }
}
