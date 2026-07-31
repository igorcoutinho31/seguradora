using Seguradora.Domain.Common;

namespace Seguradora.Domain.Events;

/// <summary>Raised when a policy is issued. Handlers (Observer pattern) react
/// without the Policy aggregate knowing who is listening — e.g. notifying the
/// customer, updating underwriting statistics.</summary>
public sealed class PolicyIssuedEvent : IDomainEvent
{
    public Guid PolicyId { get; }
    public Guid CustomerId { get; }
    public DateTime OccurredOn { get; }

    public PolicyIssuedEvent(Guid policyId, Guid customerId)
    {
        PolicyId = policyId;
        CustomerId = customerId;
        OccurredOn = DateTime.UtcNow;
    }
}
