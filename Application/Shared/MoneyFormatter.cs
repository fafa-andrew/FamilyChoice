using System.Globalization;

namespace Application.Shared;

public static class MoneyFormatter
{
    private const string CurrencySymbol = "GHS";
    private const int CurrencyPositivePattern = 2;
    private const int CurrencyNegativePattern = 12;

    private static readonly CultureInfo GhanaCedisCulture = CreateGhanaCedisCulture();

    public static string Format(long pesewas)
    {
        var cedis = MoneyConverter.ToCedis(pesewas);
        return cedis.ToString("C", GhanaCedisCulture);
    }

    private static CultureInfo CreateGhanaCedisCulture()
    {
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.CurrencySymbol = CurrencySymbol;
        culture.NumberFormat.CurrencyDecimalDigits = 2;
        culture.NumberFormat.CurrencyPositivePattern = CurrencyPositivePattern;
        culture.NumberFormat.CurrencyNegativePattern = CurrencyNegativePattern;

        return culture;
    }
}
