using MediatR;
using Microsoft.Extensions.Logging;
using Seguradora.Application.Common;
using Seguradora.Domain.Events;

namespace Seguradora.Application.Events;

/// <summary>Observer: reacts to PolicyIssuedEvent without IssuePolicyCommandHandler
/// knowing this handler exists. Additional handlers (e.g. send welcome email,
/// notify underwriting) can be added the same way.</summary>
public sealed class PolicyIssuedEventHandler : INotificationHandler<DomainEventNotification<PolicyIssuedEvent>>
{
    private readonly ILogger<PolicyIssuedEventHandler> _logger;

    public PolicyIssuedEventHandler(ILogger<PolicyIssuedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(DomainEventNotification<PolicyIssuedEvent> notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Policy {PolicyId} issued for customer {CustomerId} at {OccurredOn}",
            notification.DomainEvent.PolicyId,
            notification.DomainEvent.CustomerId,
            notification.DomainEvent.OccurredOn);

        return Task.CompletedTask;
    }
}
