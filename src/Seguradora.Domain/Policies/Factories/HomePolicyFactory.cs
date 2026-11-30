using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Factories;

public sealed class HomePolicyFactory : IPolicyFactory
{
    public InsuranceType SupportedType => InsuranceType.Home;

    public Policy Create(Guid customerId, string policyNumber, Money insuredAmount, Money premium, DateTime startDate)
    {
        var coverages = new[]
        {
            new Coverage("Incêndio", insuredAmount, insuredAmount.Multiply(0.02m)),
            new Coverage("Danos Elétricos", insuredAmount.Multiply(0.3m), insuredAmount.Multiply(0.02m)),
        };

        return new Policy(customerId, InsuranceType.Home, policyNumber, premium, startDate, startDate.AddYears(1), coverages);
    }
}
