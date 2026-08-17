using System.Globalization;
using System.Text.Json;
using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public class CurrencyApiService : ICurrencyApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public CurrencyApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<CurrencyViewModel?> GetLiveRatesAsync()
        {
            // 1. ADIM: Canlı Merkez Bankası API (Frankfurter - ECB)
            try
            {
                var url = "https://api.frankfurter.dev/v1/latest?from=USD&to=TRY,EUR,GBP";
                using var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);

                    if (doc.RootElement.TryGetProperty("rates", out var rates))
                    {
                        decimal usdToTry = rates.GetProperty("TRY").GetDecimal();
                        decimal eurRate = rates.GetProperty("EUR").GetDecimal(); // 1 USD = ~0.92 EUR
                        decimal gbpRate = rates.GetProperty("GBP").GetDecimal(); // 1 USD = ~0.78 GBP

                        // Doğru Çapraz Kur Hesaplaması
                        decimal eurToTry = usdToTry / eurRate;
                        decimal gbpToTry = usdToTry / gbpRate;

                        return new CurrencyViewModel
                        {
                            UsdToTry = Math.Round(usdToTry, 2),
                            EurToTry = Math.Round(eurToTry, 2),
                            GbpToTry = Math.Round(gbpToTry, 2),
                            LastUpdated = DateTime.Now
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Frankfurter Currency Error]: {ex.Message}");
            }

            // 2. ADIM: Yedek Servis - RapidAPI Currency Exchange
            var apiKey = _config["RapidApi:CurrencyApiKey"]
               ?? _config["RapidApi:ApiKey"]
               ?? "ae52b59b77msh80ff6cb75208cf4p15f636jsne64ff6390237";

            var currencyHost = _config["RapidApi:CurrencyHost"] ?? "currency-exchange.p.rapidapi.com";

            try
            {
                // İstekleri paralel çalıştırarak gecikmeyi önle
                var usdTask = GetRapidRate("USD", "TRY", apiKey, currencyHost);
                var eurTask = GetRapidRate("EUR", "TRY", apiKey, currencyHost);
                var gbpTask = GetRapidRate("GBP", "TRY", apiKey, currencyHost);

                await Task.WhenAll(usdTask, eurTask, gbpTask);

                var usd = await usdTask;
                var eur = await eurTask;
                var gbp = await gbpTask;

                if (usd > 0)
                {
                    return new CurrencyViewModel
                    {
                        UsdToTry = Math.Round(usd, 2),
                        EurToTry = Math.Round(eur > 0 ? eur : usd * 1.08m, 2),
                        GbpToTry = Math.Round(gbp > 0 ? gbp : usd * 1.28m, 2),
                        LastUpdated = DateTime.Now
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RapidAPI Currency Error]: {ex.Message}");
            }

            return null;
        }

        private async Task<decimal> GetRapidRate(string from, string to, string key, string host)
        {
            try
            {
                var url = $"https://{host}/exchange?from={from}&to={to}&q=1.0";
                var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Add("x-rapidapi-key", key);
                req.Headers.Add("x-rapidapi-host", host);

                using var res = await _httpClient.SendAsync(req);
                if (res.IsSuccessStatusCode)
                {
                    var text = await res.Content.ReadAsStringAsync();
                    if (decimal.TryParse(text.Trim().Trim('"'), NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                    {
                        return val;
                    }
                }
                else
                {
                    var errorBody = await res.Content.ReadAsStringAsync();
                    Console.WriteLine($"[CurrencyApi {from}->{to} Error {res.StatusCode}]: {errorBody}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CurrencyApi {from}->{to} Exception]: {ex.Message}");
            }

            return 0;
        }
    }
}