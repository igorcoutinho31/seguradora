using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Seguradora.Domain.Claims;

namespace Seguradora.Infrastructure.Persistence.Configurations;

public sealed class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.ToTable("Claims");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.PolicyId).IsRequired();
        builder.Property(c => c.ClaimNumber).IsRequired().HasMaxLength(64);
        builder.HasIndex(c => c.ClaimNumber).IsUnique();
        builder.Property(c => c.Description).IsRequired().HasMaxLength(1000);
        builder.Property(c => c.IncidentDate).IsRequired();
        builder.Property(c => c.FiledAt).IsRequired();
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(32);

        builder.OwnsOne(c => c.ClaimedAmount, amount =>
        {
            amount.Property(m => m.Amount).HasColumnName("ClaimedAmount");
            amount.Property(m => m.Currency).HasColumnName("ClaimedAmountCurrency").HasMaxLength(3);
        });

        builder.Ignore(c => c.DomainEvents);
    }
}
