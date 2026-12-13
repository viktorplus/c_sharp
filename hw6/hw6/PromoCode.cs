namespace Shop;

internal class PromoCode
{
    private const int MinPercent = 1;
    private const int MaxPercent = 50;

    private int percent;

    public string Code { get; }

    public int Percent
    {
        get
        {
            return this.percent;
        }
        set
        {
            if (value < MinPercent || value > MaxPercent)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value), $"Знижка має бути від {MinPercent} до {MaxPercent} %");
            }

            this.percent = value;
        }
    }

    // Скільки разів код ще можна використати
    public int UsesLeft { get; private set; }

    public bool IsActive => this.UsesLeft > 0;

    public PromoCode(string code, int percent, int maxUses)
    {
        this.Code = code;
        this.Percent = percent;    // через властивість, щоб спрацювала перевірка
        this.UsesLeft = maxUses;
    }

    // Використовує код один раз і повертає суму зі знижкою
    public decimal Apply(decimal total)
    {
        if (!this.IsActive)
        {
            throw new InvalidOperationException($"Промокод {this.Code} вичерпано");
        }

        this.UsesLeft--;
        return total * (100 - this.Percent) / 100;
    }
}
