namespace Shop;

internal class SmsNotifier : INotifier
{
    public string Channel => "SMS";

    public void Send(string recipient, string text)
    {
        Console.WriteLine($"{this.Channel} на {recipient}: {text}");
    }
}
