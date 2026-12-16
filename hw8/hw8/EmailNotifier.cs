namespace Shop;

internal class EmailNotifier : INotifier
{
    public string Channel => "Email";

    public void Send(string recipient, string text)
    {
        Console.WriteLine($"{this.Channel} для {recipient}: {text}");
    }
}
