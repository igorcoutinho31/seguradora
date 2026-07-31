using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies;

/// <summary>Builder pattern: assembles a Policy step by step (coverages added
/// one at a time, term configured, premium set) before the aggregate is
/// constructed, keeping the Policy constructor itself simple and valid-by-construction.</summary>
public sealed class PolicyBuilder
{
    private readonly List<Coverage> _coverages = new();
    private Guid _customerId;
    private InsuranceType _type;
    private string _policyNumber = string.Empty;
    private Money _premium = Money.Zero();
    private DateTime _startDate = DateTime.UtcNow.Date;
    private DateTime? _endDate;

    public PolicyBuilder ForCustomer(Guid customerId)
    {
        _customerId = customerId;
        return this;
    }

    public PolicyBuilder OfType(InsuranceType type)
    {
        _type = type;
        return this;
    }

    public PolicyBuilder WithPolicyNumber(string policyNumber)
    {
        _policyNumber = policyNumber;
        return this;
    }

    public PolicyBuilder WithPremium(Money premium)
    {
        _premium = premium;
        return this;
    }

    public PolicyBuilder WithTerm(DateTime startDate, DateTime endDate)
    {
        _startDate = startDate;
        _endDate = endDate;
        return this;
    }

    public PolicyBuilder AddCoverage(Coverage coverage)
    {
        _coverages.Add(coverage);
        return this;
    }

    public Policy Build()
    {
        var endDate = _endDate ?? _startDate.AddYears(1);
        return new Policy(_customerId, _type, _policyNumber, _premium, _startDate, endDate, _coverages);
    }
}
