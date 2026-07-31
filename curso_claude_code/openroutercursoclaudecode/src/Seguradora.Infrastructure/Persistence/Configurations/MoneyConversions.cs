using System.Globalization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Seguradora.Domain.Common;

namespace Seguradora.Infrastructure.Persistence.Configurations;

/// <summary>Packs Money into a single "amount|currency" column. Simpler and
/// more reliable than mapping it as a nested owned type, especially when
/// Money lives inside another owned type's collection (e.g. Coverage).</summary>
internal static class MoneyConversions
{
    public static readonly ValueConverter<Money, string> Converter = new(
        money => $"{money.Amount.ToString(CultureInfo.InvariantCulture)}|{money.Currency}",
        value => ParseMoney(value));

    private static Money ParseMoney(string value)
    {
        var parts = value.Split('|');
        return new Money(decimal.Parse(parts[0], CultureInfo.InvariantCulture), parts[1]);
    }
}
