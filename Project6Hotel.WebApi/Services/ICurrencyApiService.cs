using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public interface ICurrencyApiService
    {
        Task<CurrencyViewModel?> GetLiveRatesAsync();
    }
}