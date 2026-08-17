using Project6Hotel.Models;

namespace Project6Hotel.Services
{
    public interface IBookingApiService
    {
        Task<List<HotelItemViewModel>> GetHotelsAsync(string cityName, DateTime checkIn, DateTime checkOut, int adults = 2);
    }
}