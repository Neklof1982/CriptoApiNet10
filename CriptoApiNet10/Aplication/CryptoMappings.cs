using CriptoApiNet10.Domain;

namespace CriptoApiNet10.Aplication
{
    public static class CryptoMappings
    {
        public static CryptoPriceItem ToCryptoPriceItem(this Crypto crypto, DateTime utcNow) => 
        new ()
        {
            Id = crypto.Id,
            Symbol = crypto.Symbol,
            Name = crypto.Name,
            PriceUsd = crypto.PriceUsd,
            LastUpdateUtc = utcNow
        };
   
    }
}

