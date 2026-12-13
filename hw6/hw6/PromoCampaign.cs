namespace Shop;

internal class PromoCampaign
{
    private PromoCode[] codes = new PromoCode[10];

    public int Count { get; private set; }

    public void Add(PromoCode code)
    {
        if (this.Count == this.codes.Length)
        {
            throw new InvalidOperationException($"Акція вже має {this.codes.Length} промокодів");
        }

        this.codes[this.Count] = code;
        this.Count++;
    }

    // Шукає промокод без урахування регістру, null — не знайдено
    public PromoCode? this[string code]
    {
        get
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (string.Equals(this.codes[i].Code, code, StringComparison.OrdinalIgnoreCase))
                {
                    return this.codes[i];
                }
            }

            return null;
        }
    }
}
