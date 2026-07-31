namespace Seguradora.Domain.Policies.Factories;

/// <summary>Abstract Factory: resolves the concrete IPolicyFactory for a
/// given InsuranceType so callers never branch on the type themselves.</summary>
public sealed class PolicyFactoryProvider
{
    private readonly IReadOnlyDictionary<InsuranceType, IPolicyFactory> _factories;

    public PolicyFactoryProvider(IEnumerable<IPolicyFactory> factories)
    {
        _factories = factories.ToDictionary(f => f.SupportedType);
    }

    public IPolicyFactory GetFactory(InsuranceType type)
    {
        if (!_factories.TryGetValue(type, out var factory))
            throw new InvalidOperationException($"No policy factory registered for {type}.");

        return factory;
    }
}
