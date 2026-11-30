using Microsoft.EntityFrameworkCore;
using Seguradora.Domain.Claims;
using Seguradora.Domain.Customers;
using Seguradora.Domain.Policies;

namespace Seguradora.Infrastructure.Persistence;

public sealed class SeguradoraDbContext : DbContext
{
    public SeguradoraDbContext(DbContextOptions<SeguradoraDbContext> options) : base(options) { }

    public DbSet<Policy> Policies => Set<Policy>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeguradoraDbContext).Assembly);
    }
}
