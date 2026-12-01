namespace Application.Shared;

public static class MoneyConverter
{
    public static long ToPesewas(decimal cedis)
    {
        var pesewas = Math.Round(cedis * 100, MidpointRounding.AwayFromZero);
        return decimal.ToInt64(pesewas);
    }

    public static decimal ToCedis(long pesewas) => pesewas / 100m;
}
