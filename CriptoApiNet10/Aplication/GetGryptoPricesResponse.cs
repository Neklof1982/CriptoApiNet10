namespace CriptoApiNet10.Aplication
{
    public record GetGryptoPricesResponse
    {
        public IReadOnlyCollection<CryptoPriceItem> CryptoPrices { get; init; } 
        = Array.Empty<CryptoPriceItem>();
    }
}
