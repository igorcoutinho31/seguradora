using FluentAssertions;
using Seguradora.Domain.Common;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Specifications;
using Xunit;

namespace Seguradora.Domain.Tests.Policies;

public class PolicyEligibleForRenewalSpecificationTests
{
    [Fact]
    public void IsSatisfiedBy_ActivePolicyNearingEnd_ReturnsTrue()
    {
        var referenceDate = new DateTime(2026, 1, 1);
        var policy = new Policy(
            Guid.NewGuid(), InsuranceType.Auto, "POL-1", new Money(500m),
            referenceDate.AddYears(-1), referenceDate.AddDays(10),
            new[] { new Coverage("Colisão", new Money(10000m), new Money(500m)) });
        policy.Issue();

        var spec = new PolicyEligibleForRenewalSpecification(referenceDate);

        spec.IsSatisfiedBy(policy).Should().BeTrue();
    }

    [Fact]
    public void IsSatisfiedBy_DraftPolicy_ReturnsFalse()
    {
        var referenceDate = new DateTime(2026, 1, 1);
        var policy = new Policy(
            Guid.NewGuid(), InsuranceType.Auto, "POL-2", new Money(500m),
            referenceDate.AddYears(-1), referenceDate.AddDays(10),
            new[] { new Coverage("Colisão", new Money(10000m), new Money(500m)) });

        var spec = new PolicyEligibleForRenewalSpecification(referenceDate);

        spec.IsSatisfiedBy(policy).Should().BeFalse();
    }

    [Fact]
    public void And_CombinesTwoSpecifications()
    {
        var referenceDate = new DateTime(2026, 1, 1);
        var policy = new Policy(
            Guid.NewGuid(), InsuranceType.Auto, "POL-3", new Money(500m),
            referenceDate.AddYears(-1), referenceDate.AddDays(10),
            new[] { new Coverage("Colisão", new Money(10000m), new Money(500m)) });
        policy.Issue();

        var eligibleForRenewal = new PolicyEligibleForRenewalSpecification(referenceDate);
        var combined = eligibleForRenewal.And(eligibleForRenewal);

        combined.IsSatisfiedBy(policy).Should().BeTrue();
    }
}
