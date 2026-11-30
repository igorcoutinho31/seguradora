using Seguradora.Domain.Common;

namespace Seguradora.Domain.Customers;

/// <summary>CPF value object. Validates the standard Brazilian check-digit algorithm.</summary>
public sealed class Document : ValueObject
{
    public string Number { get; }

    public Document(string number)
    {
        var digits = new string((number ?? string.Empty).Where(char.IsDigit).ToArray());

        if (!IsValidCpf(digits))
            throw new ArgumentException("Invalid CPF document.", nameof(number));

        Number = digits;
    }

    private static bool IsValidCpf(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            return false;

        var digits = cpf.Select(c => c - '0').ToArray();

        int CalculateCheckDigit(int count)
        {
            var sum = 0;
            for (var i = 0; i < count; i++)
                sum += digits[i] * (count + 1 - i);

            var remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }

        return CalculateCheckDigit(9) == digits[9] && CalculateCheckDigit(10) == digits[10];
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Number;
    }

    public override string ToString() => Number;
}
