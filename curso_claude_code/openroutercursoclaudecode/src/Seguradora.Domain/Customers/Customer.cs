using Seguradora.Domain.Common;

namespace Seguradora.Domain.Customers;

public sealed class Customer : AggregateRoot
{
    public string Name { get; private set; }
    public Document Document { get; }
    public string Email { get; private set; }
    public DateTime BirthDate { get; }
    public RiskProfile RiskProfile { get; private set; }

    // Required by EF Core: Document is an owned-type navigation and cannot be
    // bound through the public constructor.
    private Customer()
    {
        Name = string.Empty;
        Document = null!;
        Email = string.Empty;
    }

    public Customer(string name, Document document, string email, DateTime birthDate, RiskProfile riskProfile = RiskProfile.Medium)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required.", nameof(email));

        Name = name;
        Document = document;
        Email = email;
        BirthDate = birthDate;
        RiskProfile = riskProfile;
    }

    public int Age(DateTime asOf)
    {
        var age = asOf.Year - BirthDate.Year;
        if (BirthDate.Date > asOf.AddYears(-age)) age--;
        return age;
    }

    public void UpdateRiskProfile(RiskProfile riskProfile) => RiskProfile = riskProfile;

    public int RiskScore() => RiskProfile switch
    {
        RiskProfile.Low => 10,
        RiskProfile.Medium => 40,
        RiskProfile.High => 80,
        _ => 40
    };
}
