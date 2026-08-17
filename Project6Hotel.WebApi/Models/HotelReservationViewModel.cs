namespace Project6Hotel.Models
{
    public class HotelReservationViewModel
    {
        public string HotelName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public double ReviewScore { get; set; }
        public string ReviewScoreWord { get; set; } = "Çok İyi";
        public int ReviewCount { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int AdultCount { get; set; }
        public int TotalNights => Math.Max(1, (int)(CheckOutDate - CheckInDate).TotalDays);
        public decimal TotalPrice => PricePerNight * TotalNights;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}