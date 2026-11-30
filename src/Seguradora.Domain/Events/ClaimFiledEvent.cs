using Seguradora.Domain.Common;

namespace Seguradora.Domain.Events;

public sealed class ClaimFiledEvent : IDomainEvent
{
    public Guid ClaimId { get; }
    public Guid PolicyId { get; }
    public DateTime OccurredOn { get; }

    public ClaimFiledEvent(Guid claimId, Guid policyId)
    {
        ClaimId = claimId;
        PolicyId = policyId;
        OccurredOn = DateTime.UtcNow;
    }
}
