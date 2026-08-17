using System.Text.Json;
using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public class BookingApiService : IBookingApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public BookingApiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        }

        public async Task<List<HotelItemViewModel>> GetHotelsAsync(string cityName, DateTime checkIn, DateTime checkOut, int adults = 2)
        {
            var hotelList = new List<HotelItemViewModel>();

            if (string.IsNullOrWhiteSpace(cityName)) cityName = "Istanbul";
            var queryCity = NormalizeCity(cityName);

            var inDate = checkIn < DateTime.Today ? DateTime.Today.AddDays(7).ToString("yyyy-MM-dd") : checkIn.ToString("yyyy-MM-dd");
            var outDate = checkOut <= checkIn ? DateTime.Today.AddDays(10).ToString("yyyy-MM-dd") : checkOut.ToString("yyyy-MM-dd");
            if (adults <= 0) adults = 2;

            var apiKey = _config["RapidApi:BookingApiKey"]
                         ?? _config["RapidApi:ApiKey"]
                         ?? "ae52b59b77msh80ff6cb75208cf4p15f636jsne64ff6390237";

            var bookingHost = _config["RapidApi:BookingHost"] ?? "booking-com15.p.rapidapi.com";

            try
            {
                // 1. ADIM: RapidAPI - Şehre Ait dest_id ve search_type Bilgisini Çek
                string destId = "";
                string searchType = "city";

                var locUrl = $"https://{bookingHost}/api/v1/hotels/searchDestination?query={Uri.EscapeDataString(queryCity)}";
                var locReq = new HttpRequestMessage(HttpMethod.Get, locUrl);
                locReq.Headers.Add("x-rapidapi-key", apiKey);
                locReq.Headers.Add("x-rapidapi-host", bookingHost);

                using var locRes = await _httpClient.SendAsync(locReq);
                var locJson = await locRes.Content.ReadAsStringAsync();

                if (!locRes.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[RapidAPI Destination Error {locRes.StatusCode}]: {locJson}");
                    return hotelList;
                }

                using var locDoc = JsonDocument.Parse(locJson);
                if (locDoc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.ValueKind == JsonValueKind.Array && dataArr.GetArrayLength() > 0)
                {
                    var firstMatch = dataArr[0];

                    if (firstMatch.TryGetProperty("dest_id", out var dIdProp))
                    {
                        destId = dIdProp.ValueKind == JsonValueKind.Number
                            ? dIdProp.GetInt64().ToString()
                            : dIdProp.GetString() ?? "";
                    }

                    if (firstMatch.TryGetProperty("search_type", out var sTypeProp))
                        searchType = sTypeProp.GetString() ?? "city";
                    else if (firstMatch.TryGetProperty("dest_type", out var dTypeProp))
                        searchType = dTypeProp.GetString() ?? "city";
                }

                if (string.IsNullOrEmpty(destId))
                {
                    Console.WriteLine($"[RapidAPI]: '{cityName}' için dest_id bulunamadı.");
                    return hotelList;
                }

                // 2. ADIM: RapidAPI - Bulunan dest_id ile Canlı Otelleri Çek
                var hotelsUrl = $"https://{bookingHost}/api/v1/hotels/searchHotels?dest_id={destId}&search_type={searchType}&arrival_date={inDate}&departure_date={outDate}&adults={adults}&room_qty=1&page_number=1&currency_code=TRY";
                var hotelReq = new HttpRequestMessage(HttpMethod.Get, hotelsUrl);
                hotelReq.Headers.Add("x-rapidapi-key", apiKey);
                hotelReq.Headers.Add("x-rapidapi-host", bookingHost);

                using var hotelRes = await _httpClient.SendAsync(hotelReq);
                var hotelJson = await hotelRes.Content.ReadAsStringAsync();

                if (!hotelRes.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[RapidAPI SearchHotels Error {hotelRes.StatusCode}]: {hotelJson}");
                    return hotelList;
                }

                using var hDoc = JsonDocument.Parse(hotelJson);
                JsonElement hotelArray = default;
                bool hasArray = false;

                if (hDoc.RootElement.TryGetProperty("data", out var hData))
                {
                    if (hData.TryGetProperty("hotels", out var hots) && hots.ValueKind == JsonValueKind.Array)
                    {
                        hotelArray = hots;
                        hasArray = true;
                    }
                    else if (hData.TryGetProperty("result", out var resArr) && resArr.ValueKind == JsonValueKind.Array)
                    {
                        hotelArray = resArr;
                        hasArray = true;
                    }
                    else if (hData.ValueKind == JsonValueKind.Array)
                    {
                        hotelArray = hData;
                        hasArray = true;
                    }
                }

                if (hasArray)
                {
                    foreach (var rawItem in hotelArray.EnumerateArray())
                    {
                        var item = rawItem.TryGetProperty("property", out var propObj) ? propObj : rawItem;

                        var hotel = new HotelItemViewModel
                        {
                            City = cityName,
                            Currency = "TRY"
                        };

                        // 1. Otel Adı
                        if (item.TryGetProperty("name", out var n1)) hotel.Name = n1.GetString() ?? "";
                        else if (item.TryGetProperty("hotel_name", out var n2)) hotel.Name = n2.GetString() ?? "";

                        // 2. Fotoğraf
                        if (item.TryGetProperty("photoUrls", out var photos) && photos.ValueKind == JsonValueKind.Array && photos.GetArrayLength() > 0)
                        {
                            hotel.MainPhotoUrl = photos[0].GetString();
                        }
                        else if (item.TryGetProperty("main_photo_url", out var p1))
                        {
                            hotel.MainPhotoUrl = p1.GetString()?.Replace("square60", "square500");
                        }

                        // 3. Adres
                        if (item.TryGetProperty("wishlistName", out var a1)) hotel.Address = a1.GetString();
                        else if (item.TryGetProperty("address", out var a2)) hotel.Address = a2.GetString();
                        else hotel.Address = $"{cityName} Merkez";

                        // 4. Puan & Skor
                        if (item.TryGetProperty("reviewScore", out var r1) && r1.ValueKind == JsonValueKind.Number)
                            hotel.ReviewScore = Math.Round(r1.GetDouble(), 1);
                        else if (item.TryGetProperty("review_score", out var r2) && r2.ValueKind == JsonValueKind.Number)
                            hotel.ReviewScore = Math.Round(r2.GetDouble(), 1);

                        // 5. Yorum Sayısı
                        if (item.TryGetProperty("reviewCount", out var c1) && c1.ValueKind == JsonValueKind.Number)
                            hotel.ReviewCount = c1.GetInt32();
                        else if (item.TryGetProperty("review_nr", out var c2) && c2.ValueKind == JsonValueKind.Number)
                            hotel.ReviewCount = c2.GetInt32();

                        hotel.ReviewScoreWord = hotel.ReviewScore >= 9.0 ? "Mükemmel" : (hotel.ReviewScore >= 8.0 ? "Çok İyi" : "İyi");

                        // 6. Fiyat (RapidAPI Fiyat Yapısı)
                        if (item.TryGetProperty("priceBreakdown", out var pb) && pb.TryGetProperty("grossPrice", out var gp) && gp.TryGetProperty("value", out var pVal) && pVal.ValueKind == JsonValueKind.Number)
                        {
                            hotel.Price = Math.Round(pVal.GetDecimal(), 0);
                        }
                        else if (item.TryGetProperty("min_total_price", out var minP) && minP.ValueKind == JsonValueKind.Number)
                        {
                            hotel.Price = Math.Round(minP.GetDecimal(), 0);
                        }

                        if (!string.IsNullOrWhiteSpace(hotel.Name))
                        {
                            hotelList.Add(hotel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RapidAPI Booking Exception]: {ex.Message}");
            }

            return hotelList;
        }

        private string NormalizeCity(string text)
        {
            return text
                .Replace("İ", "I").Replace("ı", "i")
                .Replace("ğ", "g").Replace("Ğ", "G")
                .Replace("ü", "u").Replace("Ü", "U")
                .Replace("ş", "s").Replace("Ş", "S")
                .Replace("ö", "o").Replace("Ö", "O")
                .Replace("ç", "c").Replace("Ç", "c")
                .Trim();
        }
    }
}