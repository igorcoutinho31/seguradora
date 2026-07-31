using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguradora.Domain.Customers;

namespace Seguradora.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(200);
        builder.Property(c => c.BirthDate).IsRequired();
        builder.Property(c => c.RiskProfile).HasConversion<string>().HasMaxLength(32);

        builder.OwnsOne(c => c.Document, document =>
        {
            document.Property(d => d.Number).HasColumnName("Document").HasMaxLength(11);
            document.HasIndex(d => d.Number).IsUnique();
        });

        builder.Ignore(c => c.DomainEvents);
    }
}
