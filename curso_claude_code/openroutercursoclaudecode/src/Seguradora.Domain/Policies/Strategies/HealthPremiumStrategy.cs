using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

public sealed class HealthPremiumStrategy : IPremiumCalculationStrategy
{
    public InsuranceType SupportedType => InsuranceType.Health;

    public Money Calculate(PremiumCalculationInput input)
    {
        var baseRate = 0.06m;
        var ageFactor = 1 + Math.Max(0, input.CustomerAge - 30) * 0.015m;
        var riskFactor = 1 + input.RiskScore / 90m;

        return input.InsuredAmount.Multiply(baseRate * ageFactor * riskFactor);
    }
}
