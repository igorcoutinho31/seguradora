using Microsoft.EntityFrameworkCore;
using Seguradora.Domain.Claims;

namespace Seguradora.Infrastructure.Persistence.Repositories;

public sealed class ClaimRepository : IClaimRepository
{
    private readonly SeguradoraDbContext _context;

    public ClaimRepository(SeguradoraDbContext context)
    {
        _context = context;
    }

    public Task<Claim?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Claims.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Claim>> GetByPolicyIdAsync(Guid policyId, CancellationToken cancellationToken = default) =>
        await _context.Claims.Where(c => c.PolicyId == policyId).ToListAsync(cancellationToken);

    public async Task AddAsync(Claim claim, CancellationToken cancellationToken = default) =>
        await _context.Claims.AddAsync(claim, cancellationToken);
}
