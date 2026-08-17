using Microsoft.AspNetCore.Mvc;
using Project6Hotel.Models;
using Project6Hotel.Services;

namespace Project6Hotel.Controllers
{
    public class HotelController : Controller
    {
        private readonly IBookingApiService _bookingService;
        private readonly IWeatherApiService _weatherService;
        private readonly ICurrencyApiService _currencyService;

        public HotelController(
            IBookingApiService bookingService,
            IWeatherApiService weatherService,
            ICurrencyApiService currencyService)
        {
            _bookingService = bookingService;
            _weatherService = weatherService;
            _currencyService = currencyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchCity = "Istanbul",
            DateTime? checkInDate = null,
            DateTime? checkOutDate = null,
            int adultCount = 2)
        {
            // 1. Şehir ve Tarih Kontrolleri
            if (string.IsNullOrWhiteSpace(searchCity)) searchCity = "Istanbul";

            var checkIn = checkInDate ?? DateTime.Today.AddDays(7);
            var checkOut = checkOutDate ?? checkIn.AddDays(3);

            if (checkOut <= checkIn)
            {
                checkOut = checkIn.AddDays(1);
            }

            if (adultCount < 1) adultCount = 1;

            // 2. Servisleri İzole Çağır (Biri hata alsa diğeri kesinlikle çalışır)
            var hotelsTask = SafeGetHotelsAsync(searchCity, checkIn, checkOut, adultCount);
            var weatherTask = SafeGetWeatherAsync(searchCity);
            var currencyTask = SafeGetCurrencyAsync();

            await Task.WhenAll(hotelsTask, weatherTask, currencyTask);

            // 3. ViewModel Oluştur
            var dashboardModel = new HotelDashboardViewModel
            {
                SearchCity = searchCity,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                AdultCount = adultCount,
                Hotels = await hotelsTask,
                Weather = await weatherTask,
                ExchangeRates = await currencyTask
            };

            return View(dashboardModel);
        }

        private async Task<List<HotelItemViewModel>> SafeGetHotelsAsync(string city, DateTime checkIn, DateTime checkOut, int adults)
        {
            try { return await _bookingService.GetHotelsAsync(city, checkIn, checkOut, adults); }
            catch (Exception ex)
            {
                Console.WriteLine($"[Hotels Task Error]: {ex.Message}");
                return new List<HotelItemViewModel>();
            }
        }

        private async Task<WeatherViewModel?> SafeGetWeatherAsync(string city)
        {
            try { return await _weatherService.GetCityWeatherAsync(city); }
            catch (Exception ex)
            {
                Console.WriteLine($"[Weather Task Error]: {ex.Message}");
                return null;
            }
        }

        private async Task<CurrencyViewModel?> SafeGetCurrencyAsync()
        {
            try { return await _currencyService.GetLiveRatesAsync(); }
            catch (Exception ex)
            {
                Console.WriteLine($"[Currency Task Error]: {ex.Message}");
                return null;
            }
        }

        [HttpGet]
        public IActionResult Reserve(
    string name,
    string city,
    string address,
    decimal price,
    double score,
    string photo,
    DateTime? checkIn,
    DateTime? checkOut,
    int adults = 2)
        {
            var model = new HotelReservationViewModel
            {
                HotelName = name ?? "Seçilen Otel",
                City = city ?? "Elazığ",
                Address = address ?? $"{city} Merkez",
                PricePerNight = price > 0 ? price : 3500,
                ReviewScore = score > 0 ? score : 8.5,
                PhotoUrl = photo ?? "https://images.unsplash.com/photo-1566073771259-6a8506099945?auto=format&fit=crop&w=800&q=80",
                CheckInDate = checkIn ?? DateTime.Today.AddDays(7),
                CheckOutDate = checkOut ?? DateTime.Today.AddDays(10),
                AdultCount = adults > 0 ? adults : 2,
                ReviewScoreWord = score >= 9.0 ? "Mükemmel" : (score >= 8.0 ? "Çok İyi" : "İyi")
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Favorites()
        {
            return View();
        }
    }
}