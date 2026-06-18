using CriptoApiNet10.Domain;

namespace CriptoApiNet10.Infrastructure
{
    public class InMemoryCriptoRepository : ICryptoRepository
    {
        private readonly List<Crypto> _cryptos;

        public InMemoryCriptoRepository()
        {
            _cryptos = new List<Crypto>
            {
                new ("bitcoin", "BTC", "Bitcoin", 50000m),
                new ("ethereum", "ETH", "Ethereum", 3000m),
                new ("solana", "SOL", "Solana", 170m),
                new ("ripple", "XRP", "Ripple", 0.5m),
                new ("dogecoin", "DOGE", "Dogecoin", 0.09m),
                new ("polkadot", "DOT", "Polkadot", 10m),
                new ("chainlink", "LINK", "Chainlink", 20m),
                new ("litecoin", "LTC", "Litecoin", 100m),
                new ("cardano", "ADA", "Cardano", 0.4m),
                new ("tron", "TRX", "Tron", 0.1m)
            };
        }

        public IReadOnlyCollection<Crypto> GetAllCryptos() => _cryptos.AsReadOnly();

        public Crypto? GetCryptoById(string id) => 
            _cryptos.FirstOrDefault(c => c.Id == id);
    }
}
