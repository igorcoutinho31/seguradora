using Seguradora.Domain.Common;

namespace Seguradora.Domain.Policies;

public sealed class Coverage : ValueObject
{
    public string Name { get; }
    public Money InsuredAmount { get; }
    public Money Deductible { get; }

    // Required by EF Core: InsuredAmount/Deductible are owned-type
    // navigations and cannot be bound through the public constructor.
    private Coverage()
    {
        Name = string.Empty;
        InsuredAmount = Money.Zero();
        Deductible = Money.Zero();
    }

    public Coverage(string name, Money insuredAmount, Money deductible)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Coverage name is required.", nameof(name));

        Name = name;
        InsuredAmount = insuredAmount;
        Deductible = deductible;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Name;
        yield return InsuredAmount;
        yield return Deductible;
    }
}
