using System.Linq.Expressions;
using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Specifications;

/// <summary>Specification pattern: a policy is eligible for renewal when it
/// is Active and within 30 days of its end date. Composable with And/Or/Not
/// instead of scattering this rule across use cases.</summary>
public sealed class PolicyEligibleForRenewalSpecification : Specification<Policy>
{
    private readonly DateTime _referenceDate;

    public PolicyEligibleForRenewalSpecification(DateTime referenceDate)
    {
        _referenceDate = referenceDate;
    }

    public override Expression<Func<Policy, bool>> ToExpression()
    {
        var renewalWindowStart = _referenceDate.AddDays(30);
        return policy => policy.Status == PolicyStatus.Active && policy.EndDate <= renewalWindowStart;
    }
}
