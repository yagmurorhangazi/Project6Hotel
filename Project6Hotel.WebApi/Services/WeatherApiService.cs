using System.Globalization;
using System.Text.Json;
using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public class WeatherApiService : IWeatherApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public WeatherApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        }

        public async Task<WeatherViewModel?> GetCityWeatherAsync(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName)) cityName = "Istanbul";

            // 1. ADIM: Open-Meteo ile Şehrin Koordinatını Bul ve Canlı Hava Durumunu Al
            try
            {
                var geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityName)}&count=1&language=tr&format=json";
                using var geoRes = await _httpClient.GetAsync(geoUrl);

                if (geoRes.IsSuccessStatusCode)
                {
                    var geoJson = await geoRes.Content.ReadAsStringAsync();
                    using var geoDoc = JsonDocument.Parse(geoJson);

                    if (geoDoc.RootElement.TryGetProperty("results", out var resList) && resList.GetArrayLength() > 0)
                    {
                        var first = resList[0];
                        double lat = first.GetProperty("latitude").GetDouble();
                        double lon = first.GetProperty("longitude").GetDouble();

                        var wUrl = $"https://api.open-meteo.com/v1/forecast?latitude={lat.ToString(CultureInfo.InvariantCulture)}&longitude={lon.ToString(CultureInfo.InvariantCulture)}&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m";
                        using var wRes = await _httpClient.GetAsync(wUrl);

                        if (wRes.IsSuccessStatusCode)
                        {
                            var wJson = await wRes.Content.ReadAsStringAsync();
                            using var wDoc = JsonDocument.Parse(wJson);
                            var current = wDoc.RootElement.GetProperty("current");

                            double temp = current.GetProperty("temperature_2m").GetDouble();
                            double feels = current.GetProperty("apparent_temperature").GetDouble();
                            int humidity = current.GetProperty("relative_humidity_2m").GetInt32();
                            double wind = current.GetProperty("wind_speed_10m").GetDouble();
                            int wCode = current.GetProperty("weather_code").GetInt32();

                            return new WeatherViewModel
                            {
                                CityName = cityName,
                                Temperature = Math.Round(temp, 1),
                                FeelsLike = Math.Round(feels, 1),
                                Humidity = humidity,
                                WindSpeed = Math.Round(wind, 1),
                                Description = GetWeatherDescription(wCode)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Weather Geocoding Exception]: {ex.Message}");
            }

            // 2. ADIM: Yedek Servis - RapidAPI Open Weather Map
            try
            {
                var cleanCity = NormalizeCity(cityName);
                var apiKey = _config["RapidApi:WeatherApiKey"]
               ?? _config["RapidApi:ApiKey"]
               ?? "ae52b59b77msh80ff6cb75208cf4p15f636jsne64ff6390237";
                var weatherHost = _config["RapidApi:WeatherHost"] ?? "open-weather13.p.rapidapi.com";

                var url = $"https://{weatherHost}/city/{Uri.EscapeDataString(cleanCity)}/EN";
                var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Add("x-rapidapi-key", apiKey);
                req.Headers.Add("x-rapidapi-host", weatherHost);

                using var res = await _httpClient.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var json = await res.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("main", out var mainProp))
                    {
                        double rawTemp = mainProp.GetProperty("temp").GetDouble();
                        double tempC = rawTemp > 50 ? (rawTemp - 32) * 5 / 9 : rawTemp;

                        double rawFeels = mainProp.GetProperty("feels_like").GetDouble();
                        double feelsC = rawFeels > 50 ? (rawFeels - 32) * 5 / 9 : rawFeels;

                        string desc = "Açık / Güneşli";
                        if (root.TryGetProperty("weather", out var wArr) && wArr.GetArrayLength() > 0)
                        {
                            var w0 = wArr[0];
                            if (w0.TryGetProperty("description", out var dProp))
                                desc = TranslateRapidDescription(dProp.GetString() ?? "");
                        }

                        return new WeatherViewModel
                        {
                            CityName = cityName,
                            Temperature = Math.Round(tempC, 1),
                            FeelsLike = Math.Round(feelsC, 1),
                            Humidity = mainProp.GetProperty("humidity").GetInt32(),
                            Description = desc
                        };
                    }
                }
                else
                {
                    var err = await res.Content.ReadAsStringAsync();
                    Console.WriteLine($"[RapidAPI Weather Error {res.StatusCode}]: {err}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RapidAPI Weather Exception]: {ex.Message}");
            }

            return null;
        }

        private string NormalizeCity(string city)
        {
            return city
                .Replace("ı", "i").Replace("I", "i")
                .Replace("İ", "i")
                .Replace("ğ", "g").Replace("Ğ", "g")
                .Replace("ü", "u").Replace("Ü", "u")
                .Replace("ş", "s").Replace("Ş", "s")
                .Replace("ö", "o").Replace("Ö", "o")
                .Replace("ç", "c").Replace("Ç", "c")
                .Trim();
        }

        private string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Açık ve Güneşli",
                1 or 2 => "Az Bulutlu",
                3 => "Parçalı Bulutlu",
                45 or 48 => "Sisli",
                51 or 53 or 55 => "Hafif Çisenti",
                61 or 63 or 65 => "Yağmurlu",
                71 or 73 or 75 => "Karlı",
                80 or 81 or 82 => "Sağanak Yağışlı",
                95 or 96 or 99 => "Gök Gürültülü Fırtına",
                _ => "Açık"
            };
        }

        private string TranslateRapidDescription(string desc)
        {
            var d = desc.ToLower();
            if (d.Contains("clear") || d.Contains("sun")) return "Güneşli / Açık";
            if (d.Contains("few clouds") || d.Contains("scattered")) return "Az Bulutlu";
            if (d.Contains("broken") || d.Contains("overcast") || d.Contains("cloud")) return "Parçalı Bulutlu";
            if (d.Contains("rain") || d.Contains("drizzle") || d.Contains("shower")) return "Yağmurlu";
            if (d.Contains("snow")) return "Karlı";
            if (d.Contains("thunder")) return "Gök Gürültülü";
            if (d.Contains("mist") || d.Contains("fog") || d.Contains("haze")) return "Sisli";
            return "Açık";
        }
    }
}