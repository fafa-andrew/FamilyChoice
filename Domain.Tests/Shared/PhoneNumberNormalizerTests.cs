using Domain.Shared;

namespace Domain.Tests.Shared;

public class PhoneNumberNormalizerTests
{
    [Theory]
    [InlineData("0244123456", "233244123456")]
    [InlineData("024 412 3456", "233244123456")]
    [InlineData("024-412-3456", "233244123456")]
    [InlineData("+233 24 412 3456", "233244123456")]
    [InlineData("233244123456", "233244123456")]
    public void Normalize_AcceptedFormats_ReturnsStoredForm(string phone, string expected)
    {
        var result = PhoneNumberNormalizer.Normalize(phone);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("0244123", "233244123")]
    [InlineData("024 412", "23324412")]
    [InlineData("233244", "233244")]
    [InlineData("4123", "4123")]
    public void NormalizeFragment_PartialNumber_ReturnsStoredFragment(string term, string expected)
    {
        var result = PhoneNumberNormalizer.NormalizeFragment(term);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("momo-sample")]
    public void NormalizeFragment_NoDigits_ReturnsNull(string term)
    {
        var result = PhoneNumberNormalizer.NormalizeFragment(term);

        Assert.Null(result);
    }
}
