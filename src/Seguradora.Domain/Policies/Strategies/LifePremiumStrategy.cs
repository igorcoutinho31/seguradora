using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

public sealed class LifePremiumStrategy : IPremiumCalculationStrategy
{
    public InsuranceType SupportedType => InsuranceType.Life;

    public Money Calculate(PremiumCalculationInput input)
    {
        var baseRate = 0.02m;
        var riskFactor = 1 + input.RiskScore / 80m;
        var ageFactor = 1 + Math.Max(0, input.CustomerAge - 40) * 0.01m;

        return input.InsuredAmount.Multiply(baseRate * riskFactor * ageFactor);
    }
}
