namespace Shop;

// Оформлення замовлення не знає, email це чи SMS: канал приходить ззовні через конструктор
internal class CheckoutService
{
    private INotifier notifier;

    public CheckoutService(INotifier notifier)
    {
        this.notifier = notifier;
    }

    public void PlaceOrder(int number, string contact, decimal total)
    {
        Console.WriteLine($"Замовлення №{number} на {total} грн оформлено");
        this.notifier.Send(contact, $"Ваше замовлення №{number} на {total} грн прийнято. Дякуємо за покупку!");
        Console.WriteLine($"Підтвердження надіслано: {this.notifier.Channel}");
    }
}
