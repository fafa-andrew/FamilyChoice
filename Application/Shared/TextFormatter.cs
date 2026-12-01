using System.Globalization;

namespace Application.Shared;

public static class TextFormatter
{
    public static string Summary(string message, int size = 25)
    {
        message = message.Trim();
        var msgLength = message.Length;

        if (msgLength <= size) return message;
        message = message[..size].Trim();
        message += "...";
        return message;
    }
    
    public static string FormatAsMoney(decimal amount, int decimalPlaces = 2)
    {
        if (decimalPlaces > 5) decimalPlaces = 5;

        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.CurrencySymbol = "GHS";
        culture.NumberFormat.CurrencyDecimalDigits = decimalPlaces;
        culture.NumberFormat.CurrencyPositivePattern = 2; // "GHS n"
        culture.NumberFormat.CurrencyNegativePattern = 12; // "-GHS n"

        return amount.ToString("C", culture);
    }
    
    public static string FormatInteger(int n) => n <= 0 ? "0" : $"{n:#,#}";
    
    public static string FormatDecimal(decimal n)
    {
        if (n <= 0) return "0.00";

        var truncated = Math.Truncate(n * 100) / 100;
        return truncated.ToString("#,0.00");
    }
}