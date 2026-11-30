using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Factories;

/// <summary>Factory Method: each insurance line knows how to assemble its own
/// default coverages and policy term. PolicyFactoryProvider (Abstract Factory)
/// picks the right one at runtime.</summary>
public interface IPolicyFactory
{
    InsuranceType SupportedType { get; }
    Policy Create(Guid customerId, string policyNumber, Money insuredAmount, Money premium, DateTime startDate);
}
