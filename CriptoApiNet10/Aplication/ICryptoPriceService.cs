namespace CriptoApiNet10.Aplication
{
    public interface ICryptoPriceService
    {
        Task<GetGryptoPricesResponse> GetCryptoPricesAsync(CancellationToken cToken = default);
    }
}
