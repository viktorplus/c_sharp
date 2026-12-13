namespace Shop;

internal class Order
{
    private int itemsCount;
    private decimal total;

    public void Add(Product product, int quantity)
    {
        // Якщо Sell кине виняток, рядки нижче не виконаються і замовлення не зміниться
        decimal sum = product.Sell(quantity);

        this.itemsCount += quantity;
        this.total += sum;
    }

    public decimal GetTotal() => this.total;

    public void PrintInfo()
    {
        Console.WriteLine($"У замовленні {this.itemsCount} шт. на {this.total} грн");
    }
}
