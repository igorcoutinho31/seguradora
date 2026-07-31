using FluentAssertions;
using Seguradora.Domain.Common;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Strategies;
using Xunit;

namespace Seguradora.Domain.Tests.Policies;

public class PremiumCalculatorTests
{
    [Fact]
    public void Calculate_UnregisteredType_Throws()
    {
        var calculator = new PremiumCalculator(new IPremiumCalculationStrategy[] { new AutoPremiumStrategy() });
        var input = new PremiumCalculationInput(new Money(1000m), 30, 10, Array.Empty<Coverage>());

        var act = () => calculator.Calculate(InsuranceType.Life, input);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Calculate_RegisteredType_DelegatesToMatchingStrategy()
    {
        var calculator = new PremiumCalculator(new IPremiumCalculationStrategy[] { new AutoPremiumStrategy(), new HomePremiumStrategy() });
        var input = new PremiumCalculationInput(new Money(1000m), 30, 10, Array.Empty<Coverage>());

        var premium = calculator.Calculate(InsuranceType.Home, input);

        premium.Should().NotBeNull();
        premium.Currency.Should().Be("BRL");
    }
}
