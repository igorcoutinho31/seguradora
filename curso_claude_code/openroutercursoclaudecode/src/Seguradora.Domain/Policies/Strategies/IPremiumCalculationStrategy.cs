using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

/// <summary>Strategy pattern: each insurance line calculates its premium
/// differently. The context (PremiumCalculator) picks the implementation at
/// runtime based on InsuranceType instead of branching with if/switch.</summary>
public interface IPremiumCalculationStrategy
{
    InsuranceType SupportedType { get; }
    Money Calculate(PremiumCalculationInput input);
}

public sealed record PremiumCalculationInput(
    Money InsuredAmount,
    int CustomerAge,
    int RiskScore,
    IReadOnlyCollection<Coverage> Coverages);
