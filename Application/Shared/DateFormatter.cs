using Domain.DI;

namespace Application.Shared;

public interface IDateFormatter
{
    string FormatDateAndTime(DateTime date, bool overrideTimeZone = true);
    string FormatDate(DateTime date, bool overrideTimeZone = true);
    string FormatDate(DateOnly date, bool overrideTimeZone = true);
}

[AutoRegister]
public sealed class DateFormatter : IDateFormatter
{
    private const string Timezone = "Africa/Accra";
    public string FormatDateAndTime(DateTime date, bool overrideTimeZone = true)
    {
        var local = ConvertToUserTime(date, Timezone);
        return $"{local:dd MMM yyyy} at {local:HH:mm}";
    }

    public string FormatDate(DateTime date, bool overrideTimeZone = true)
    {
        var local = ConvertToUserTime(date, Timezone);
        return $"{local:dd MMM yyyy}";
    }

    public string FormatDate(DateOnly date, bool overrideTimeZone = true)
    {
        var utc = DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
        var local = ConvertToUserTime(utc, Timezone);
        return $"{local:dd MMM yyyy}";
    }

    private static DateTime ConvertToUserTime(DateTime utc, string timeZone)
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, tz);
    }
}