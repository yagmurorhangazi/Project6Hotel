using Microsoft.AspNetCore.Mvc;
using Project6Hotel.Models;
using Project6Hotel.Services;

namespace Project6Hotel.ViewComponents
{
    public class _DashboardHotelListComponentPartial : ViewComponent
    {
        private readonly IBookingApiService _bookingService;

        public _DashboardHotelListComponentPartial(IBookingApiService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string city, DateTime checkIn, DateTime checkOut, int adults = 2)
        {
            var hotels = await _bookingService.GetHotelsAsync(city, checkIn, checkOut, adults);
            return View(hotels);
        }
    }
}