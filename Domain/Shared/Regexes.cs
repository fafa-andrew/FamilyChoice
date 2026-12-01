using System.Text.RegularExpressions;

namespace Domain.Shared;

public static class Regexes
{
    private const RegexOptions DefaultOptions = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    private static readonly TimeSpan Timeout = TimeSpan.FromMilliseconds(250);

    // Email
    private const string EmailCorePattern = @"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,63}";
    private const string EmailPattern = "^" + EmailCorePattern + "$";
    
    public static readonly Regex EmailRegex = new(EmailPattern, DefaultOptions, Timeout);

    // Phone
    private const string PhoneCorePattern = @"(?:\+?233[\s.\-]?|0)[235]\d[\s.\-]?\d{3}[\s.\-]?\d{4}";
    public const string PhoneRegexPattern = "^" + PhoneCorePattern + "$";
    public static readonly Regex PhoneRegex = new(PhoneRegexPattern, DefaultOptions, Timeout);

    // General
    public const string AlphaNumericPattern = @"^[a-zA-Z0-9!@#$%&*()\s?'""\:;.,_+={}\[\]\\/\-]+$";

    public static readonly Regex AlphaNumericRegex = new(AlphaNumericPattern, DefaultOptions, Timeout);
    public const string SlugPattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";
    public static readonly Regex SlugRegex = new(SlugPattern, DefaultOptions, Timeout);
    public static readonly Regex NonSlugCharactersRegex = new("[^a-z0-9]+", DefaultOptions, Timeout);
    public const string SkuPattern = "^[A-Z0-9]+(?:-[A-Z0-9]+)*$";
    public static readonly Regex SkuRegex = new(SkuPattern, DefaultOptions, Timeout);
}