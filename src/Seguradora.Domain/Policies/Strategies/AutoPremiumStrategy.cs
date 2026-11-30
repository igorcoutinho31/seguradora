using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

public sealed class AutoPremiumStrategy : IPremiumCalculationStrategy
{
    public InsuranceType SupportedType => InsuranceType.Auto;

    public Money Calculate(PremiumCalculationInput input)
    {
        var baseRate = 0.04m;
        var riskFactor = 1 + input.RiskScore / 100m;
        var ageFactor = input.CustomerAge < 25 ? 1.3m : 1.0m;

        return input.InsuredAmount.Multiply(baseRate * riskFactor * ageFactor);
    }
}
