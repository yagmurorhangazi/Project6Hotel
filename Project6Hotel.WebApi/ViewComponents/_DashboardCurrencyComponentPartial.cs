using Microsoft.AspNetCore.Mvc;
using Project6Hotel.Services;

namespace Project6Hotel.ViewComponents
{
    public class _DashboardCurrencyComponentPartial : ViewComponent
    {
        private readonly ICurrencyApiService _currencyService;

        public _DashboardCurrencyComponentPartial(ICurrencyApiService currencyService)
        {
            _currencyService = currencyService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _currencyService.GetLiveRatesAsync();
            return View(data);
        }
    }
}