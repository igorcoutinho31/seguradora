using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies.Strategies;

/// <summary>Strategy context: resolves the right IPremiumCalculationStrategy
/// for the requested InsuranceType and delegates to it.</summary>
public sealed class PremiumCalculator
{
    private readonly IReadOnlyDictionary<InsuranceType, IPremiumCalculationStrategy> _strategies;

    public PremiumCalculator(IEnumerable<IPremiumCalculationStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(s => s.SupportedType);
    }

    public Money Calculate(InsuranceType type, PremiumCalculationInput input)
    {
        if (!_strategies.TryGetValue(type, out var strategy))
            throw new InvalidOperationException($"No premium strategy registered for {type}.");

        return strategy.Calculate(input);
    }
}
