using Microsoft.AspNetCore.Mvc;

namespace TarimSulamaProjesiV2.Models
{
    public class WeatherData
    {
        public string TempCelsius { get; set; }
        public string Condition { get; set; }
        public string Humidity { get; set; }
    }
}