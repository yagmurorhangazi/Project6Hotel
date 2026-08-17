namespace Project6Hotel.Models
{
    public class CurrencyViewModel
    {
        public string BaseCurrency { get; set; } = "TRY";
        public decimal UsdToTry { get; set; }
        public decimal EurToTry { get; set; }
        public decimal GbpToTry { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}