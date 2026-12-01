namespace Domain.Shared;

public static class PhoneNumberNormalizer
{
    private const string CountryCode = "233";

    public static string Normalize(string validatedPhone)
    {
        var digits = ExtractDigits(validatedPhone);
        return ToCountryCode(digits);
    }

    public static string? NormalizeFragment(string term)
    {
        var digits = ExtractDigits(term);
        return digits.Length == 0 ? null : ToCountryCode(digits);
    }

    private static string ExtractDigits(string value)
    {
        var digits = value.Where(char.IsDigit).ToArray();
        return new string(digits);
    }

    private static string ToCountryCode(string digits)
    {
        return digits.StartsWith('0') ? CountryCode + digits[1..] : digits;
    }
}
