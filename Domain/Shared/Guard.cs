using System.Text.Json;
using System.Text.RegularExpressions;

namespace Domain.Shared;

public static class Guard
{
    public static string AgainstBadString(
        string value,
        int maxLength,
        string fieldName,
        Regex regex,
        string formatErrorMessage)
    {
        var trimmed = AgainstNullOrWhiteSpace(value, fieldName);
        trimmed = AgainstMaxLength(trimmed, maxLength, fieldName);
        trimmed = AgainstInvalidFormat(trimmed, regex, fieldName, formatErrorMessage);
        return trimmed;
    }

    public static string? AgainstBadOptionalString(
        string? value,
        int maxLength,
        string fieldName,
        Regex regex,
        string formatErrorMessage)
    {
        return string.IsNullOrWhiteSpace(value) 
            ? null : 
            AgainstBadString(value, maxLength, fieldName, regex, formatErrorMessage);
    }

    public static string AgainstBadPhone(string value, string fieldName, string formatErrorMessage)
    {
        var validated = AgainstBadString(value, 20, fieldName, Regexes.PhoneRegex, formatErrorMessage);
        return PhoneNumberNormalizer.Normalize(validated);
    }

    public static string AgainstBadJson(string value, string paramName, string errorMessage = "Invalid JSON.")
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(errorMessage, paramName);

        try
        {
            JsonDocument.Parse(value);
            return value;
        }
        catch (JsonException)
        {
            throw new ArgumentException(errorMessage, paramName);
        }
    }

    public static string? AgainstTooLongOptionalString(string? value, int maxLength, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value) ? null : AgainstMaxLength(value.Trim(), maxLength, fieldName);
    }

    public static string AgainstNullOrWhiteSpaceTruncated(string value, int maxLength, string fieldName)
    {
        var trimmed = AgainstNullOrWhiteSpace(value, fieldName);
        return trimmed.Length > maxLength ? trimmed[..maxLength].TrimEnd() : trimmed;
    }

    public static T AgainstNull<T>(T value, string fieldName)
    {
        return value ?? throw new ArgumentNullException(fieldName);
    }

    private static string AgainstNullOrWhiteSpace(string value, string fieldName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException($"{fieldName} is required.", fieldName)
            : value.Trim();
    }

    private static string AgainstMaxLength(string value, int maxLength, string fieldName)
    {
        return value.Length > maxLength
            ? throw new ArgumentException($"{fieldName} must be at most {maxLength} characters.", fieldName)
            : value;
    }

    private static string AgainstInvalidFormat(string value, Regex regex, string fieldName, string message)
    {
        return !regex.IsMatch(value) ? throw new ArgumentException(message, fieldName) : value;
    }
}
