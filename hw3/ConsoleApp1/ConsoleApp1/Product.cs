namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;
    private int soldCount;      // за замовчуванням 0
    private User? lastBuyer;    // null, поки товар ніхто не купив

    // Основний конструктор
    public Product(string name, decimal price, int stock)
    {
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    // Стандартна партія: 10 одиниць
    public Product(string name, decimal price) : this(name, price, 10) { }

    public string GetName() => this.name;
    public decimal GetPrice() => this.price;
    public int GetStock() => this.stock;
    public int GetSoldCount() => this.soldCount;

    public bool Sell(int quantity)
    {
        if (quantity > this.stock)
        {
            return false;
        }

        this.stock -= quantity;
        this.soldCount += quantity;
        return true;
    }

    public void Restock(int quantity)
    {
        this.stock += quantity;
    }

    public void RegisterBuyer(User user)
    {
        this.lastBuyer = user;
    }

    // Знижка у відсотках
    public void ApplyDiscount(int percent)
    {
        this.price = this.price * (100 - percent) / 100;
    }

    // Знижка за промокодом
    public void ApplyDiscount(string promoCode)
    {
        int percent = promoCode switch
        {
            "WINTER10" => 10,
            "BLACKFRIDAY" => 30,
            _ => 0
        };

        this.ApplyDiscount(percent);
    }

    public void PrintInfo()
    {
        Console.WriteLine(
            $"{this.name} | {this.price} грн | на складі: {this.stock} | продано: {this.soldCount} | " +
            $"останній покупець: {this.lastBuyer?.GetName() ?? "ще не купували"}");
    }
}
