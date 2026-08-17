using System.Text.Json.Serialization;

namespace Project6Hotel.DTOs.Weather
{
    public class WeatherResponseDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("main")]
        public WeatherMainDto? Main { get; set; }

        [JsonPropertyName("weather")]
        public List<WeatherDescriptionDto> Weather { get; set; } = new();

        [JsonPropertyName("wind")]
        public WeatherWindDto? Wind { get; set; }
    }

    public class WeatherMainDto
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }

        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }
    }

    public class WeatherDescriptionDto
    {
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = string.Empty;
    }

    public class WeatherWindDto
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }
    }
}