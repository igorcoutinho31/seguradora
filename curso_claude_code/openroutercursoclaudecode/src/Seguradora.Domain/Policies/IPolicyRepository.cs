namespace Seguradora.Domain.Policies;

/// <summary>Repository pattern: the Domain declares the persistence contract
/// it needs; Infrastructure provides the EF Core implementation (and a
/// caching Decorator around it).</summary>
public interface IPolicyRepository
{
    Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Policy>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task AddAsync(Policy policy, CancellationToken cancellationToken = default);
    void Update(Policy policy);
}
