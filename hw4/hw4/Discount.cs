namespace Shop;

internal static class Discount
{
    public const int MaxPercent = 50;

    // Повертає ціну зі знижкою
    public static decimal Apply(decimal price, int percent)
    {
        if (percent < 0 || percent > MaxPercent)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), $"Знижка має бути від 0 до {MaxPercent} %");
        }

        return price * (100 - percent) / 100;
    }
}
