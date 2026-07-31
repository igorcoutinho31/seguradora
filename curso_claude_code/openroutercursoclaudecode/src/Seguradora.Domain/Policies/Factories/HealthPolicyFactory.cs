using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Factories;

public sealed class HealthPolicyFactory : IPolicyFactory
{
    public InsuranceType SupportedType => InsuranceType.Health;

    public Policy Create(Guid customerId, string policyNumber, Money insuredAmount, Money premium, DateTime startDate)
    {
        var coverages = new[]
        {
            new Coverage("Internação", insuredAmount, insuredAmount.Multiply(0.1m)),
            new Coverage("Consultas", insuredAmount.Multiply(0.2m), Money.Zero(insuredAmount.Currency)),
        };

        return new Policy(customerId, InsuranceType.Health, policyNumber, premium, startDate, startDate.AddYears(1), coverages);
    }
}
