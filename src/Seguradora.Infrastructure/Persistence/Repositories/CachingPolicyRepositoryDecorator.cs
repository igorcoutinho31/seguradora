using Microsoft.Extensions.Caching.Memory;
using Seguradora.Domain.Policies;

namespace Seguradora.Infrastructure.Persistence.Repositories;

/// <summary>Decorator pattern: adds read-through caching around any
/// IPolicyRepository implementation without changing PolicyRepository or its
/// callers. Registered in DI as the outermost IPolicyRepository.</summary>
public sealed class CachingPolicyRepositoryDecorator : IPolicyRepository
{
    private static readonly MemoryCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    private readonly IPolicyRepository _inner;
    private readonly IMemoryCache _cache;

    public CachingPolicyRepositoryDecorator(IPolicyRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"policy:{id}";
        if (_cache.TryGetValue(cacheKey, out Policy? cached))
            return cached;

        var policy = await _inner.GetByIdAsync(id, cancellationToken);
        if (policy is not null)
            _cache.Set(cacheKey, policy, CacheOptions);

        return policy;
    }

    public Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default) =>
        _inner.GetByPolicyNumberAsync(policyNumber, cancellationToken);

    public Task<IReadOnlyList<Policy>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        _inner.GetByCustomerIdAsync(customerId, cancellationToken);

    public async Task AddAsync(Policy policy, CancellationToken cancellationToken = default)
    {
        await _inner.AddAsync(policy, cancellationToken);
        _cache.Remove($"policy:{policy.Id}");
    }

    public void Update(Policy policy)
    {
        _inner.Update(policy);
        _cache.Remove($"policy:{policy.Id}");
    }
}
