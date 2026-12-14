namespace Shop;

internal class NotEnoughBonusException : Exception
{
    // Скільки бонусів реально є на картці
    public decimal Available { get; }

    public NotEnoughBonusException(decimal available, decimal requested)
        : base($"Недостатньо бонусів: є {available}, потрібно {requested}")
    {
        this.Available = available;
    }
}
