using Microsoft.EntityFrameworkCore;
using Seguradora.Domain.Policies;

namespace Seguradora.Infrastructure.Persistence.Repositories;

public sealed class PolicyRepository : IPolicyRepository
{
    private readonly SeguradoraDbContext _context;

    public PolicyRepository(SeguradoraDbContext context)
    {
        _context = context;
    }

    public Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Policies.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default) =>
        _context.Policies.FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber, cancellationToken);

    public async Task<IReadOnlyList<Policy>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        await _context.Policies.Where(p => p.CustomerId == customerId).ToListAsync(cancellationToken);

    public async Task AddAsync(Policy policy, CancellationToken cancellationToken = default) =>
        await _context.Policies.AddAsync(policy, cancellationToken);

    public void Update(Policy policy)
    {
        // Policies fetched via GetByIdAsync are already tracked by this
        // scoped context; EF's change tracker detects mutations to them
        // automatically on SaveChanges. Only attach explicitly when the
        // instance is genuinely detached (calling Update() on an
        // already-tracked owned-collection graph corrupts its shadow keys).
        if (_context.Entry(policy).State == EntityState.Detached)
            _context.Policies.Update(policy);
    }
}
