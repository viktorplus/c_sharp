namespace Shop;

internal class ReturnRequest
{
    private const int ReturnDays = 14;          // скільки днів можна повернути товар, який не підійшов
    private const decimal DeliveryCost = 70;    // вартість доставки

    private string productName;
    private decimal price;
    private ReturnReason reason;
    private int daysSincePurchase;
    private decimal? manualRefund;              // null, якщо менеджер суму не змінював

    public ReturnRequest(string productName, decimal price, ReturnReason reason, int daysSincePurchase)
    {
        this.productName = productName;
        this.price = price;
        this.reason = reason;
        this.daysSincePurchase = daysSincePurchase;
    }

    // Сума повернення за правилами магазину
    public decimal GetRefund()
    {
        if (this.reason == ReturnReason.ChangedMind && this.daysSincePurchase > ReturnDays)
        {
            return 0;
        }

        return this.reason switch
        {
            ReturnReason.Defective => this.price,
            ReturnReason.WrongItem => this.price + DeliveryCost,
            ReturnReason.ChangedMind => this.price,
            _ => throw new InvalidOperationException("Невідома причина повернення")
        };
    }

    // Сума, яку встановив менеджер
    public void SetManualRefund(decimal amount)
    {
        if (amount < 0 || amount > this.price)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), $"Сума має бути від 0 до {this.price} грн");
        }

        this.manualRefund = amount;
    }

    public decimal GetFinalRefund() => this.manualRefund ?? this.GetRefund();

    public void PrintInfo()
    {
        string note = this.manualRefund.HasValue ? " (змінено менеджером)" : "";

        Console.WriteLine(
            $"{this.productName}, причина {this.reason}, {this.daysSincePurchase} дн. — " +
            $"до повернення {this.GetFinalRefund()} грн{note}");
    }
}
