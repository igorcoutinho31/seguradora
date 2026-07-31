using FluentAssertions;
using Seguradora.Domain.Common;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Strategies;
using Xunit;

namespace Seguradora.Domain.Tests.Policies;

public class AutoPremiumStrategyTests
{
    [Fact]
    public void Calculate_YoungDriver_AppliesAgeSurcharge()
    {
        var strategy = new AutoPremiumStrategy();
        var insuredAmount = new Money(50_000m);

        var youngDriverInput = new PremiumCalculationInput(insuredAmount, CustomerAge: 20, RiskScore: 0, Coverages: Array.Empty<Coverage>());
        var adultDriverInput = new PremiumCalculationInput(insuredAmount, CustomerAge: 35, RiskScore: 0, Coverages: Array.Empty<Coverage>());

        var youngPremium = strategy.Calculate(youngDriverInput);
        var adultPremium = strategy.Calculate(adultDriverInput);

        youngPremium.Amount.Should().BeGreaterThan(adultPremium.Amount);
    }

    [Fact]
    public void Calculate_HigherRiskScore_YieldsHigherPremium()
    {
        var strategy = new AutoPremiumStrategy();
        var insuredAmount = new Money(50_000m);

        var lowRisk = strategy.Calculate(new PremiumCalculationInput(insuredAmount, 35, RiskScore: 0, Array.Empty<Coverage>()));
        var highRisk = strategy.Calculate(new PremiumCalculationInput(insuredAmount, 35, RiskScore: 80, Array.Empty<Coverage>()));

        highRisk.Amount.Should().BeGreaterThan(lowRisk.Amount);
    }

    [Fact]
    public void SupportedType_IsAuto()
    {
        new AutoPremiumStrategy().SupportedType.Should().Be(InsuranceType.Auto);
    }
}
