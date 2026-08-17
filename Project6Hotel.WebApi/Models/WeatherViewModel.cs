namespace Project6Hotel.Models
{
    public class WeatherViewModel
    {
        public string CityName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Description { get; set; } = string.Empty;
        public string IconCode { get; set; } = string.Empty;

        // Dinamik ikon URL'i üretmek için yardımcı property
        public string IconUrl => !string.IsNullOrEmpty(IconCode)
            ? $"https://openweathermap.org/img/wn/{IconCode}@2x.png"
            : string.Empty;
    }
}