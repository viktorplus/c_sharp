namespace Shop;

// Що вміє будь-який канал підтвердження замовлення
internal interface INotifier
{
    string Channel { get; }
    void Send(string recipient, string text);
}
