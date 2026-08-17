using System.Text.Json.Serialization;

namespace Project6Hotel.DTOs.Booking
{
    public class BookingHotelListResponseDto
    {
        [JsonPropertyName("data")]
        public BookingHotelDataDto? Data { get; set; }
    }

    public class BookingHotelDataDto
    {
        [JsonPropertyName("result")]
        public List<BookingHotelItemDto> Result { get; set; } = new();
    }

    public class BookingHotelItemDto
    {
        [JsonPropertyName("hotel_id")]
        public int HotelId { get; set; }

        [JsonPropertyName("hotel_name")]
        public string HotelName { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("main_photo_url")]
        public string? MainPhotoUrl { get; set; }

        [JsonPropertyName("review_score")]
        public double ReviewScore { get; set; }

        [JsonPropertyName("review_score_word")]
        public string? ReviewScoreWord { get; set; }

        [JsonPropertyName("review_nr")]
        public int ReviewCount { get; set; }

        [JsonPropertyName("price_breakdown")]
        public BookingPriceBreakdownDto? PriceBreakdown { get; set; }
    }

    public class BookingPriceBreakdownDto
    {
        [JsonPropertyName("gross_price")]
        public BookingGrossPriceDto? GrossPrice { get; set; }
    }

    public class BookingGrossPriceDto
    {
        [JsonPropertyName("value")]
        public decimal Value { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "EUR";
    }
}