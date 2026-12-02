namespace Domain.Entities.Orders;

public static class DeliveryFeeCalculator
{
    public const long FreeDeliveryThresholdPesewas = 50_000;
    public const long StandardDeliveryFeePesewas = 2_500;

    public static long Calculate(long subtotalPesewas)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotalPesewas);

        return subtotalPesewas is 0 or >= FreeDeliveryThresholdPesewas
            ? 0
            : StandardDeliveryFeePesewas;
    }
}
