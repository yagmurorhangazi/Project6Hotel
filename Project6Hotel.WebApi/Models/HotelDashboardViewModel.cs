namespace Project6Hotel.Models
{
    public class HotelDashboardViewModel
    {
      
        public string SearchCity { get; set; } = "Istanbul";
        public DateTime CheckInDate { get; set; } = DateTime.Today;
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(3);
        public int AdultCount { get; set; } = 2;

        
        public List<HotelItemViewModel> Hotels { get; set; } = new();
        public WeatherViewModel? Weather { get; set; }
        public CurrencyViewModel? ExchangeRates { get; set; }
    }
}