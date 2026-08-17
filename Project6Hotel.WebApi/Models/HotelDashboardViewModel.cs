namespace Project6Hotel.Models
{
    public class HotelDashboardViewModel
    {
        // Arama ve Filtre Parametreleri
        public string SearchCity { get; set; } = "Istanbul";
        public DateTime CheckInDate { get; set; } = DateTime.Today;
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(3);
        public int AdultCount { get; set; } = 2;

        // Sayfada Gösterilecek Veri Listeleri ve Widget'lar
        public List<HotelItemViewModel> Hotels { get; set; } = new();
        public WeatherViewModel? Weather { get; set; }
        public CurrencyViewModel? ExchangeRates { get; set; }
    }
}