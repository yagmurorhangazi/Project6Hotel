using Microsoft.AspNetCore.Mvc;
using Project6Hotel.Services;

namespace Project6Hotel.ViewComponents
{
    public class _DashboardWeatherComponentPartial : ViewComponent
    {
        private readonly IWeatherApiService _weatherApiService;

        public _DashboardWeatherComponentPartial(IWeatherApiService weatherApiService)
        {
            _weatherApiService = weatherApiService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string? city = null, string? cityName = null, string? searchCity = null)
        {
            var targetCity = !string.IsNullOrWhiteSpace(city) ? city
                           : (!string.IsNullOrWhiteSpace(cityName) ? cityName
                           : (!string.IsNullOrWhiteSpace(searchCity) ? searchCity : "Istanbul"));

            var weather = await _weatherApiService.GetCityWeatherAsync(targetCity);
            return View(weather);
        }
    }
}