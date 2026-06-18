namespace CriptoApiNet10.Aplication
{
    public record CryptoPriceItem
    {
        public string Id { get; set; } = default!;
        public string Symbol { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal PriceUsd { get; set; }
        public DateTime LastUpdateUtc { get; set; }

    }
}
