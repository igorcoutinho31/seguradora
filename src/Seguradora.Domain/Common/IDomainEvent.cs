namespace Seguradora.Domain.Common;

/// <summary>
/// Marker for domain events raised by aggregates. Kept free of any messaging
/// library dependency so the Domain layer stays framework-agnostic; the
/// Application layer maps these to MediatR notifications (Observer pattern).
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
