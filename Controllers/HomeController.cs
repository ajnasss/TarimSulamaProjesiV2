using System.Diagnostics;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using TarimSulamaProjesiV2.Models;

namespace TarimSulamaProjesiV2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    
    public IActionResult Privacy()
    {
        return View();
    }
    // Index methodu Hava durumu ve Takvim verilerini iþler.
    public async Task<IActionResult> Index()
    {
        // Hava durumu modelini dolduruyoruz
        WeatherData weatherData = await FetchWeatherDataAsync();

        // Takvim bilgilerini hazýrlýyoruz
        string currentDate = DateTime.Now.ToString("d MMMM yyyy");
        string currentDayOfWeek = DateTime.Now.ToString("dddd");

        // ViewBag üzerinden View'e veri aktarýyoruz
        ViewBag.WeatherData = weatherData;
        ViewBag.CurrentDate = currentDate;
        ViewBag.CurrentDayOfWeek = currentDayOfWeek;

        return View();
    }

    // OpenWeather API'den veri çeken metot
    private async Task<WeatherData> FetchWeatherDataAsync()
    {
        // OpenWeather API URL'si
        var weatherApiUrl = "https://api.openweathermap.org/data/2.5/weather?q=kocaeli&mode=xml&lang=tr&units=metric&appid=a47c1431bd8b3b8e0f44ea839055b766";

        using (HttpClient client = new HttpClient())
        {
            var response = await client.GetStringAsync(weatherApiUrl);
            var xml = XElement.Parse(response);

            // XML verisini ayrýþtýrma
            var temperature = xml.Descendants("temperature").FirstOrDefault()?.Attribute("value")?.Value;
            var condition = xml.Descendants("weather").FirstOrDefault()?.Attribute("value")?.Value;
            var humidity = xml.Descendants("humidity").FirstOrDefault()?.Attribute("value")?.Value;

            // WeatherData modelini dolduruyoruz
            return new WeatherData
            {
                TempCelsius = temperature,
                Condition = condition,
                Humidity = humidity
            };
        }
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
