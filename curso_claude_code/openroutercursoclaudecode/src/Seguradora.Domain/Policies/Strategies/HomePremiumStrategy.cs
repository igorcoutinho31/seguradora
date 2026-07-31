using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

public sealed class HomePremiumStrategy : IPremiumCalculationStrategy
{
    public InsuranceType SupportedType => InsuranceType.Home;

    public Money Calculate(PremiumCalculationInput input)
    {
        var baseRate = 0.015m;
        var riskFactor = 1 + input.RiskScore / 120m;

        return input.InsuredAmount.Multiply(baseRate * riskFactor);
    }
}
