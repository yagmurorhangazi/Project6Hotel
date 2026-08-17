using System.Text.Json.Serialization;

namespace Project6Hotel.DTOs.Booking
{
    public class BookingDestinationResponseDto
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("data")]
        public List<BookingDestinationItemDto> Data { get; set; } = new();
    }

    public class BookingDestinationItemDto
    {
        [JsonPropertyName("dest_id")]
        public string DestId { get; set; } = string.Empty;

        [JsonPropertyName("search_type")]
        public string SearchType { get; set; } = string.Empty;

        [JsonPropertyName("city_name")]
        public string? CityName { get; set; }

        [JsonPropertyName("label")]
        public string? Label { get; set; }
    }
}