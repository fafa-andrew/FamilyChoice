using Domain.Entities.Orders;

namespace Domain.Tests.Entities.Orders;

public class DeliveryFeeCalculatorTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(10_000L)]
    [InlineData(39_999L)]
    [InlineData(40_000L)]
    [InlineData(40_001L)]
    [InlineData(49_999L)]
    public void Calculate_PositiveSubtotalBelowThreshold_ReturnsStandardDeliveryFee(long subtotalPesewas)
    {
        var fee = DeliveryFeeCalculator.Calculate(subtotalPesewas);

        Assert.Equal(2_500L, fee);
    }

    [Theory]
    [InlineData(50_000L)]
    [InlineData(50_001L)]
    [InlineData(long.MaxValue)]
    public void Calculate_SubtotalAtOrAboveThreshold_ReturnsZero(long subtotalPesewas)
    {
        var fee = DeliveryFeeCalculator.Calculate(subtotalPesewas);

        Assert.Equal(0L, fee);
    }

    [Fact]
    public void Calculate_EmptyBasket_ReturnsZero()
    {
        var fee = DeliveryFeeCalculator.Calculate(0);

        Assert.Equal(0L, fee);
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void Calculate_NegativeSubtotal_Throws(long subtotalPesewas)
    {
        Action act = () => DeliveryFeeCalculator.Calculate(subtotalPesewas);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
        Assert.Equal("subtotalPesewas", exception.ParamName);
    }
}
