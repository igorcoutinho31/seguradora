using FluentAssertions;
using Seguradora.Domain.Common;
using Seguradora.Domain.Events;
using Seguradora.Domain.Policies;
using Xunit;

namespace Seguradora.Domain.Tests.Policies;

public class PolicyTests
{
    private static Policy CreateDraftPolicy() => new(
        Guid.NewGuid(), InsuranceType.Auto, "POL-TEST", new Money(500m),
        DateTime.UtcNow, DateTime.UtcNow.AddYears(1),
        new[] { new Coverage("Colisão", new Money(10_000m), new Money(500m)) });

    [Fact]
    public void Issue_DraftPolicyWithCoverages_BecomesActiveAndRaisesEvent()
    {
        var policy = CreateDraftPolicy();

        policy.Issue();

        policy.Status.Should().Be(PolicyStatus.Active);
        policy.DomainEvents.Should().ContainSingle(e => e is PolicyIssuedEvent);
    }

    [Fact]
    public void Issue_AlreadyActivePolicy_Throws()
    {
        var policy = CreateDraftPolicy();
        policy.Issue();

        var act = policy.Issue;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Issue_PolicyWithoutCoverages_Throws()
    {
        var policy = new Policy(Guid.NewGuid(), InsuranceType.Auto, "POL-NO-COV", new Money(500m),
            DateTime.UtcNow, DateTime.UtcNow.AddYears(1), Array.Empty<Coverage>());

        var act = policy.Issue;

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_ActivePolicy_SetsStatusToCancelled()
    {
        var policy = CreateDraftPolicy();
        policy.Issue();

        policy.Cancel();

        policy.Status.Should().Be(PolicyStatus.Cancelled);
    }
}
