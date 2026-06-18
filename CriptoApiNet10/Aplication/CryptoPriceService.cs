namespace CriptoApiNet10.Aplication
{
    using CriptoApiNet10.Domain;
    using System.Collections.Concurrent;

    public class CryptoPriceService : ICryptoPriceService
    {
        private readonly ICryptoRepository _repository;
        private readonly Random _random = new();

        private static readonly Dictionary<string, TimeSpan> UpdateIntervals =
            new()
            {
                ["bitcoin"] = TimeSpan.FromSeconds(1),
                ["ethereum"] = TimeSpan.FromSeconds(2),
                ["solana"] = TimeSpan.FromSeconds(3),
                ["ripple"] = TimeSpan.FromSeconds(4),
                ["cardano"] = TimeSpan.FromSeconds(5),
                ["dogecoin"] = TimeSpan.FromSeconds(1.5),
                ["polkadot"] = TimeSpan.FromSeconds(2.5),
                ["litecoin"] = TimeSpan.FromSeconds(3.5),
                ["tron"] = TimeSpan.FromSeconds(4.5),
                ["chainlink"] = TimeSpan.FromSeconds(6),
            };

        // Usará un diccionario concurrente para almacenar la próxima hora de actualización para cada criptomoneda.
        private readonly ConcurrentDictionary<string, DateTime> _nextUpdateUtc = new();

        public CryptoPriceService(ICryptoRepository repository)
        {
            _repository = repository;

            var now = DateTime.UtcNow;
            // Inicializa la próxima hora de actualización para cada criptomoneda según los intervalos definidos.
            foreach (var c in _repository.GetAllCryptos())
            {
                _nextUpdateUtc[c.Id] = now + UpdateIntervals[c.Id];
            }
        }

        public Task<GetGryptoPricesResponse> GetCryptoPricesAsync(CancellationToken cToken = default)
        {
            var now = DateTime.UtcNow;
            var items = _repository.GetAllCryptos()
                .Select(c => c.ToCryptoPriceItem(now))
                .ToList();

            return Task.FromResult(new GetGryptoPricesResponse
            {
                CryptoPrices = items
            });
        }
    }

}