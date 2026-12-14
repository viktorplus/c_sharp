namespace Shop;

internal class GoldCard : LoyaltyCard
{
    public GoldCard(string owner) : base(owner)
    {
    }

    // Базовий 1 % і ще 2 % зверху — разом 3 %
    public override void AddPurchase(decimal sum)
    {
        base.AddPurchase(sum);
        this.Bonus += sum * 2 / 100;
    }

    public override string ToString()
    {
        return base.ToString() + " (золота картка)";
    }
}
