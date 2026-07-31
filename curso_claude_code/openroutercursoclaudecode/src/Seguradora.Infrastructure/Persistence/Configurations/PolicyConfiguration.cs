using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguradora.Domain.Policies;

namespace Seguradora.Infrastructure.Persistence.Configurations;

public sealed class PolicyConfiguration : IEntityTypeConfiguration<Policy>
{
    public void Configure(EntityTypeBuilder<Policy> builder)
    {
        builder.ToTable("Policies");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.PolicyNumber).IsRequired().HasMaxLength(64);
        builder.HasIndex(p => p.PolicyNumber).IsUnique();
        builder.Property(p => p.CustomerId).IsRequired();
        builder.Property(p => p.Type).HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.StartDate).IsRequired();
        builder.Property(p => p.EndDate).IsRequired();

        builder.Property(p => p.Premium)
            .HasConversion(MoneyConversions.Converter)
            .HasColumnName("Premium")
            .HasMaxLength(64);

        builder.OwnsMany(typeof(Coverage), "_coverages", coverage =>
        {
            coverage.ToTable("PolicyCoverages");
            coverage.WithOwner().HasForeignKey("PolicyId");
            coverage.Property<int>("Id");
            coverage.HasKey("Id");
            coverage.Property("Name").HasColumnName("Name").HasMaxLength(128);

            coverage.Property<Domain.Common.Money>("InsuredAmount")
                .HasConversion(MoneyConversions.Converter)
                .HasColumnName("InsuredAmount")
                .HasMaxLength(64);

            coverage.Property<Domain.Common.Money>("Deductible")
                .HasConversion(MoneyConversions.Converter)
                .HasColumnName("Deductible")
                .HasMaxLength(64);
        });

        builder.Navigation("_coverages").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(p => p.DomainEvents);
        builder.Ignore(p => p.Coverages);
    }
}
