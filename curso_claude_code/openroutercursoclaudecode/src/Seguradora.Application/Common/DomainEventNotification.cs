using MediatR;
using Seguradora.Domain.Common;

namespace Seguradora.Application.Common;

/// <summary>Observer pattern bridge: wraps a framework-agnostic Domain event
/// as a MediatR notification so any number of handlers can subscribe without
/// the aggregate or the Domain layer knowing about MediatR.</summary>
public sealed class DomainEventNotification<TDomainEvent> : INotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }

    public DomainEventNotification(TDomainEvent domainEvent)
    {
        DomainEvent = domainEvent;
    }
}
