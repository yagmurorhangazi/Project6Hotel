using Project6Hotel.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// HTTP Client ve Servis Kayýtlarý
builder.Services.AddHttpClient<IBookingApiService, BookingApiService>();
builder.Services.AddHttpClient<IWeatherApiService, WeatherApiService>();
builder.Services.AddHttpClient<ICurrencyApiService, CurrencyApiService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hotel}/{action=Index}/{id?}");

app.Run();