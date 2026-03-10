public struct PlayPrice
{
    public readonly PriceType PriceType;
    public readonly int PriceCount;

    public PlayPrice(PriceType priceType, int priceCount)
    {
        PriceType = priceType;
        PriceCount = priceCount;
    }
}