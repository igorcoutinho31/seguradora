using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Factories;

public sealed class AutoPolicyFactory : IPolicyFactory
{
    public InsuranceType SupportedType => InsuranceType.Auto;

    public Policy Create(Guid customerId, string policyNumber, Money insuredAmount, Money premium, DateTime startDate)
    {
        var coverages = new[]
        {
            new Coverage("Colisão", insuredAmount, insuredAmount.Multiply(0.05m)),
            new Coverage("Roubo/Furto", insuredAmount, insuredAmount.Multiply(0.05m)),
        };

        return new Policy(customerId, InsuranceType.Auto, policyNumber, premium, startDate, startDate.AddYears(1), coverages);
    }
}
