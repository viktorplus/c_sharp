namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва не може бути порожньою", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більшою за 0");
        }

        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    public string GetName() => this.name;
    public int GetStock() => this.stock;

    // Продає товар і повертає суму продажу
    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за 0");
        }

        if (quantity > this.stock)
        {
            throw new InvalidOperationException(
                $"Недостатньо «{this.name}» на складі: є {this.stock}, потрібно {quantity}");
        }

        this.stock -= quantity;
        return this.price * quantity;
    }
}
