namespace Project6Hotel.Models
{
    public class HotelItemViewModel
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? MainPhotoUrl { get; set; }

        // Puanlama ve Değerlendirme
        public double ReviewScore { get; set; }
        public string? ReviewScoreWord { get; set; }
        public int ReviewCount { get; set; }

        // Fiyatlandırma
        public decimal Price { get; set; }
        public string Currency { get; set; } = "EUR";

        // Konum & Özellikler
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsFreeCancellation { get; set; }
    }
}