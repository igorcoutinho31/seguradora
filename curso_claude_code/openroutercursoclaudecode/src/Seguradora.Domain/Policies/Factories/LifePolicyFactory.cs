using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Factories;

public sealed class LifePolicyFactory : IPolicyFactory
{
    public InsuranceType SupportedType => InsuranceType.Life;

    public Policy Create(Guid customerId, string policyNumber, Money insuredAmount, Money premium, DateTime startDate)
    {
        var coverages = new[]
        {
            new Coverage("Morte Natural", insuredAmount, Money.Zero(insuredAmount.Currency)),
            new Coverage("Invalidez Permanente", insuredAmount, Money.Zero(insuredAmount.Currency)),
        };

        return new Policy(customerId, InsuranceType.Life, policyNumber, premium, startDate, startDate.AddYears(1), coverages);
    }
}
