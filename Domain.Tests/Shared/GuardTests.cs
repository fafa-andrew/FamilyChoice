using Domain.Shared;

namespace Domain.Tests.Shared;

public class GuardTests
{
    [Fact]
    public void AgainstBadString_PaddedValue_ReturnsTrimmedValue()
    {
        var result = Guard.AgainstBadString("  Gari  ", 10, "name", Regexes.AlphaNumericRegex, "Invalid");

        Assert.Equal("Gari", result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AgainstBadString_BlankValue_Throws(string value)
    {
        Assert.Throws<ArgumentException>(() =>
            Guard.AgainstBadString(value, 10, "name", Regexes.AlphaNumericRegex, "Invalid"));
    }

    [Fact]
    public void AgainstBadString_TooLong_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Guard.AgainstBadString("abcdefghijk", 10, "name", Regexes.AlphaNumericRegex, "Invalid"));
    }

    [Fact]
    public void AgainstBadString_DoesNotMatchPattern_ThrowsWithMessage()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            Guard.AgainstBadString("<script>", 20, "name", Regexes.AlphaNumericRegex, "Name is invalid."));

        Assert.StartsWith("Name is invalid.", exception.Message);
    }

    [Theory]
    [InlineData("0244123456")]
    [InlineData("024 412 3456")]
    [InlineData("+233244123456")]
    [InlineData("+233 24 412 3456")]
    [InlineData("233-24-412-3456")]
    public void AgainstBadPhone_GhanaFormats_NormalisesTo233(string value)
    {
        var result = Guard.AgainstBadPhone(value, "phone", "Invalid");

        Assert.Equal("233244123456", result);
    }

    [Fact]
    public void AgainstBadPhone_Landline_NormalisesTo233()
    {
        var result = Guard.AgainstBadPhone("0302123456", "phone", "Invalid");

        Assert.Equal("233302123456", result);
    }

    [Theory]
    [InlineData("2125551234")]
    [InlineData("+1 212 555 1234")]
    [InlineData("024412345")]
    [InlineData("02441234567")]
    [InlineData("0144123456")]
    public void AgainstBadPhone_NotAGhanaNumber_Throws(string value)
    {
        Assert.Throws<ArgumentException>(() => Guard.AgainstBadPhone(value, "phone", "Invalid"));
    }
}
