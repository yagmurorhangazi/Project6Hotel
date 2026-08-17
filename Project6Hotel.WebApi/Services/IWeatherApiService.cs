using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public interface IWeatherApiService
    {
        Task<WeatherViewModel?> GetCityWeatherAsync(string cityName);
    }
}