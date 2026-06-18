namespace CriptoApiNet10.Domain
{
    public interface ICryptoRepository
    {
        IReadOnlyCollection<Crypto> GetAllCryptos();

        Crypto? GetCryptoById(string id);
    }
}
