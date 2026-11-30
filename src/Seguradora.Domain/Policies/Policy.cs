using Seguradora.Domain.Common;
using Seguradora.Domain.Events;

namespace Seguradora.Domain.Policies;

public sealed class Policy : AggregateRoot
{
    private readonly List<Coverage> _coverages = new();

    public string PolicyNumber { get; }
    public Guid CustomerId { get; }
    public InsuranceType Type { get; }
    public Money Premium { get; private set; }
    public PolicyStatus Status { get; private set; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public IReadOnlyCollection<Coverage> Coverages => _coverages.AsReadOnly();

    // Required by EF Core: owned-type navigations (Premium, Coverages) cannot
    // be bound through the public constructor, so persistence materializes
    // instances through this one and sets properties via backing fields.
    private Policy()
    {
        PolicyNumber = string.Empty;
        CustomerId = Guid.Empty;
        Premium = Money.Zero();
    }

    public Policy(
        Guid customerId,
        InsuranceType type,
        string policyNumber,
        Money premium,
        DateTime startDate,
        DateTime endDate,
        IEnumerable<Coverage> coverages)
    {
        if (string.IsNullOrWhiteSpace(policyNumber)) throw new ArgumentException("Policy number is required.", nameof(policyNumber));
        if (endDate <= startDate) throw new ArgumentException("End date must be after start date.", nameof(endDate));

        CustomerId = customerId;
        Type = type;
        PolicyNumber = policyNumber;
        Premium = premium;
        StartDate = startDate;
        EndDate = endDate;
        Status = PolicyStatus.Draft;
        _coverages.AddRange(coverages);
    }

    public void Issue()
    {
        if (Status != PolicyStatus.Draft)
            throw new InvalidOperationException($"Only draft policies can be issued. Current status: {Status}.");
        if (_coverages.Count == 0)
            throw new InvalidOperationException("A policy must have at least one coverage to be issued.");

        Status = PolicyStatus.Active;
        RaiseDomainEvent(new PolicyIssuedEvent(Id, CustomerId));
    }

    public void Cancel()
    {
        if (Status is PolicyStatus.Cancelled or PolicyStatus.Expired)
            throw new InvalidOperationException($"Policy is already {Status}.");

        Status = PolicyStatus.Cancelled;
    }

    public bool IsActiveOn(DateTime date) =>
        Status == PolicyStatus.Active && date >= StartDate && date <= EndDate;
}
