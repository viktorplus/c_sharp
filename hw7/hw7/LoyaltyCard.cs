namespace Shop;

internal class LoyaltyCard
{
    public string Owner { get; }

    public decimal Bonus { get; protected set; }

    public LoyaltyCard(string owner)
    {
        this.Owner = owner;
    }

    // Нараховує 1 % від суми покупки
    public virtual void AddPurchase(decimal sum)
    {
        this.Bonus += sum / 100;
    }

    // Списує бонуси в рахунок оплати замовлення
    public void Redeem(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Кількість бонусів має бути більшою за 0");
        }

        if (amount > this.Bonus)
        {
            throw new NotEnoughBonusException(this.Bonus, amount);
        }

        this.Bonus -= amount;
    }

    public override string ToString()
    {
        return $"{this.Owner}: {this.Bonus} бонусів";
    }
}
