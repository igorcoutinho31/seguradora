using FluentAssertions;
using Seguradora.Domain.Common;
using Seguradora.Domain.Policies;
using Xunit;

namespace Seguradora.Domain.Tests.Policies;

public class PolicyBuilderTests
{
    [Fact]
    public void Build_WithCoveragesAndTerm_ProducesValidDraftPolicy()
    {
        var customerId = Guid.NewGuid();
        var startDate = new DateTime(2026, 1, 1);

        var policy = new PolicyBuilder()
            .ForCustomer(customerId)
            .OfType(InsuranceType.Home)
            .WithPolicyNumber("POL-BUILDER-1")
            .WithPremium(new Money(300m))
            .WithTerm(startDate, startDate.AddYears(1))
            .AddCoverage(new Coverage("Incêndio", new Money(100_000m), new Money(2_000m)))
            .Build();

        policy.CustomerId.Should().Be(customerId);
        policy.Type.Should().Be(InsuranceType.Home);
        policy.Status.Should().Be(PolicyStatus.Draft);
        policy.Coverages.Should().HaveCount(1);
    }
}
