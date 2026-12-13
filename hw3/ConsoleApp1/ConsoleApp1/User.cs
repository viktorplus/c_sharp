namespace Shop;

internal class User
{
    private string name;
    private decimal balance;
    private Product? lastPurchase;    // null до першої покупки

    // Основний конструктор
    public User(string name, decimal balance)
    {
        this.name = name;
        this.balance = balance;
    }

    // Новий користувач починає з нульовим балансом
    public User(string name) : this(name, 0) { }

    public string GetName() => this.name;
    public decimal GetBalance() => this.balance;

    public void TopUp(decimal amount)
    {
        this.balance += amount;
    }

    public bool Buy(Product product, int quantity = 1)
    {
        decimal cost = product.GetPrice() * quantity;

        // Спочатку перевіряємо гроші: якщо їх не вистачає, Sell не викликається і склад не змінюється
        if (cost > this.balance || !product.Sell(quantity))
        {
            return false;
        }

        this.balance -= cost;
        this.lastPurchase = product;
        product.RegisterBuyer(this);
        return true;
    }

    public void PrintInfo()
    {
        Console.WriteLine(
            $"{this.name} | баланс {this.balance} грн | " +
            $"остання покупка: {this.lastPurchase?.GetName() ?? "немає"}");
    }
}
