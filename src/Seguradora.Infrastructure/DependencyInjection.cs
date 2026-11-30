using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Domain.Claims;
using Seguradora.Domain.Customers;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Factories;
using Seguradora.Domain.Policies.Strategies;
using Seguradora.Infrastructure.Persistence;
using Seguradora.Infrastructure.Persistence.Repositories;

namespace Seguradora.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SeguradoraDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("Default") ?? "Data Source=seguradora.db"));

        services.AddMemoryCache();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IClaimRepository, ClaimRepository>();

        // Repository pattern + Decorator: PolicyRepository is the real
        // implementation, CachingPolicyRepositoryDecorator wraps it and is
        // what everything else resolves as IPolicyRepository.
        services.AddScoped<PolicyRepository>();
        services.AddScoped<IPolicyRepository>(sp =>
            new CachingPolicyRepositoryDecorator(
                sp.GetRequiredService<PolicyRepository>(),
                sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>()));

        // Strategy pattern implementations, resolved by PremiumCalculator.
        services.AddScoped<IPremiumCalculationStrategy, AutoPremiumStrategy>();
        services.AddScoped<IPremiumCalculationStrategy, HomePremiumStrategy>();
        services.AddScoped<IPremiumCalculationStrategy, LifePremiumStrategy>();
        services.AddScoped<IPremiumCalculationStrategy, HealthPremiumStrategy>();
        services.AddScoped<PremiumCalculator>();

        // Factory pattern implementations, resolved by PolicyFactoryProvider (Abstract Factory).
        services.AddScoped<IPolicyFactory, AutoPolicyFactory>();
        services.AddScoped<IPolicyFactory, HomePolicyFactory>();
        services.AddScoped<IPolicyFactory, LifePolicyFactory>();
        services.AddScoped<IPolicyFactory, HealthPolicyFactory>();
        services.AddScoped<PolicyFactoryProvider>();

        return services;
    }
}
