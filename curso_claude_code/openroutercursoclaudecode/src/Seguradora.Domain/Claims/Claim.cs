using Seguradora.Domain.Common;
using Seguradora.Domain.Events;

namespace Seguradora.Domain.Claims;

public sealed class Claim : AggregateRoot
{
    public Guid PolicyId { get; }
    public string ClaimNumber { get; }
    public string Description { get; }
    public DateTime IncidentDate { get; }
    public DateTime FiledAt { get; }
    public Money ClaimedAmount { get; }
    public ClaimStatus Status { get; private set; }

    // Required by EF Core: ClaimedAmount is an owned-type navigation and
    // cannot be bound through the public constructor.
    private Claim()
    {
        ClaimNumber = string.Empty;
        Description = string.Empty;
        ClaimedAmount = Money.Zero();
    }

    public Claim(Guid policyId, string claimNumber, string description, DateTime incidentDate, Money claimedAmount)
    {
        if (string.IsNullOrWhiteSpace(claimNumber)) throw new ArgumentException("Claim number is required.", nameof(claimNumber));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.", nameof(description));

        PolicyId = policyId;
        ClaimNumber = claimNumber;
        Description = description;
        IncidentDate = incidentDate;
        FiledAt = DateTime.UtcNow;
        ClaimedAmount = claimedAmount;
        Status = ClaimStatus.Filed;

        RaiseDomainEvent(new ClaimFiledEvent(Id, PolicyId));
    }

    public void Approve()
    {
        if (Status != ClaimStatus.Filed && Status != ClaimStatus.UnderReview)
            throw new InvalidOperationException($"Cannot approve a claim in status {Status}.");

        Status = ClaimStatus.Approved;
    }

    public void Reject()
    {
        if (Status != ClaimStatus.Filed && Status != ClaimStatus.UnderReview)
            throw new InvalidOperationException($"Cannot reject a claim in status {Status}.");

        Status = ClaimStatus.Rejected;
    }
}
